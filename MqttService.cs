using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Protocol;

namespace IoTClient;

public sealed class MqttService : IDisposable
{
    private IMqttClient? _client;
    private bool _disposed;
    private bool _manualDisconnect;

    public bool IsConnected => _client?.IsConnected ?? false;

    public event Action<string, MqttQualityOfServiceLevel, string, bool>? MessageReceived;
    public event Action<bool, string>? ConnectionChanged;
    public event Action<string>? ErrorOccurred;

    public async Task<bool> ConnectAsync(
        string host,
        int port,
        string clientId,
        string? username,
        string? password,
        bool useWebSocket = false,
        bool useTls = false,
        bool ignoreCertificateErrors = false,
        string wsPath = "/mqtt",
        string? caCertPath = null,
        string? clientCertPath = null,
        CancellationToken cancellationToken = default)
    {
        if (_disposed) return false;

        if (string.IsNullOrWhiteSpace(host))
        {
            ErrorOccurred?.Invoke("Broker Host를 입력해 주세요.");
            return false;
        }

        await DisconnectAsync();

        var factory = new MqttFactory();
        var client = factory.CreateMqttClient();
        _client = client;
        _manualDisconnect = false;

        client.ApplicationMessageReceivedAsync += OnApplicationMessageReceivedAsync;
        client.DisconnectedAsync += OnDisconnectedAsync;

        var trimmedHost = host.Trim();
        var optionsBuilder = new MqttClientOptionsBuilder()
            .WithClientId(string.IsNullOrWhiteSpace(clientId) ? $"cs_test_{Random.Shared.Next(1000, 10000)}" : clientId.Trim())
            .WithCleanSession();

        if (useWebSocket)
        {
            string normalizedPath = string.IsNullOrWhiteSpace(wsPath)
                ? string.Empty
                : (wsPath.Trim().StartsWith('/') ? wsPath.Trim() : "/" + wsPath.Trim());
            string scheme = useTls ? "wss" : "ws";
            string wsUri = $"{scheme}://{trimmedHost}:{port}{normalizedPath}";
            optionsBuilder.WithWebSocketServer(o => o.WithUri(wsUri));
        }
        else
        {
            optionsBuilder.WithTcpServer(trimmedHost, port);
        }

        if (useTls)
        {
            X509Certificate2Collection? caCerts = null;
            if (!ignoreCertificateErrors && !string.IsNullOrWhiteSpace(caCertPath))
            {
                try
                {
                    caCerts = LoadCaCertificates(caCertPath.Trim());
                }
                catch (Exception ex)
                {
                    ErrorOccurred?.Invoke($"CA 인증서 로드 실패: {ex.Message}");
                    await CleanupClientAsync();
                    ConnectionChanged?.Invoke(false, "Disconnected");
                    return false;
                }
            }

            X509Certificate2? clientCert = null;
            if (!string.IsNullOrWhiteSpace(clientCertPath))
            {
                try
                {
                    clientCert = new X509Certificate2(clientCertPath.Trim());
                }
                catch (Exception ex)
                {
                    ErrorOccurred?.Invoke($"Client 인증서 로드 실패: {ex.Message}");
                    await CleanupClientAsync();
                    ConnectionChanged?.Invoke(false, "Disconnected");
                    return false;
                }
            }

            optionsBuilder.WithTlsOptions(o =>
            {
                o.UseTls();

                if (clientCert is not null)
                {
                    o.WithClientCertificates([clientCert]);
                }

                if (ignoreCertificateErrors)
                {
                    o.WithCertificateValidationHandler(_ => true);
                }
                else if (caCerts is not null)
                {
                    o.WithCertificateValidationHandler(ctx =>
                    {
                        if (ctx.SslPolicyErrors == SslPolicyErrors.None) return true;
                        if (ctx.Certificate is null) return false;

                        using var chain = new X509Chain();
                        chain.ChainPolicy.TrustMode = X509ChainTrustMode.CustomRootTrust;
                        chain.ChainPolicy.CustomTrustStore.AddRange(caCerts);
                        chain.ChainPolicy.RevocationMode = X509RevocationMode.NoCheck;
                        return chain.Build(new X509Certificate2(ctx.Certificate));
                    });
                }
            });
        }

        if (!string.IsNullOrEmpty(username))
        {
            optionsBuilder.WithCredentials(username, password ?? string.Empty);
        }

        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeoutCts.CancelAfter(TimeSpan.FromSeconds(10));

        try
        {
            var result = await client.ConnectAsync(optionsBuilder.Build(), timeoutCts.Token);
            if (result.ResultCode == MqttClientConnectResultCode.Success)
            {
                string proto = useWebSocket ? (useTls ? "wss" : "ws") : (useTls ? "mqtts" : "mqtt");
                ConnectionChanged?.Invoke(true, $"Connected ({proto}://{trimmedHost}:{port})");
                return true;
            }

            ErrorOccurred?.Invoke($"MQTT 연결 거부됨: {result.ResultCode} ({result.ReasonString})");
            await CleanupClientAsync();
            ConnectionChanged?.Invoke(false, "Disconnected");
            return false;
        }
        catch (OperationCanceledException)
        {
            ErrorOccurred?.Invoke("MQTT 연결 시간 초과 (10초). 브로커 주소와 포트를 확인하세요.");
            await CleanupClientAsync();
            ConnectionChanged?.Invoke(false, "Disconnected");
            return false;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"MQTT 연결 실패: {ex.Message}");
            await CleanupClientAsync();
            ConnectionChanged?.Invoke(false, "Disconnected");
            return false;
        }
    }

    public async Task DisconnectAsync()
    {
        if (_client is null) return;

        _manualDisconnect = true;
        try
        {
            if (_client.IsConnected)
            {
                await _client.DisconnectAsync();
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"MQTT 연결 해제 중 오류: {ex.Message}");
        }
        finally
        {
            await CleanupClientAsync();
            ConnectionChanged?.Invoke(false, "Disconnected");
        }
    }

    public async Task<bool> SubscribeAsync(string topic, MqttQualityOfServiceLevel qos)
    {
        if (_client is not { IsConnected: true })
        {
            ErrorOccurred?.Invoke("MQTT 브로커에 연결되어 있지 않습니다.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(topic))
        {
            ErrorOccurred?.Invoke("구독할 토픽을 입력해 주세요.");
            return false;
        }

        try
        {
            var topicFilter = new MqttTopicFilterBuilder()
                .WithTopic(topic.Trim())
                .WithQualityOfServiceLevel(qos)
                .Build();

            await _client.SubscribeAsync(topicFilter);
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"구독 실패 ({topic}): {ex.Message}");
            return false;
        }
    }

    public async Task<bool> UnsubscribeAsync(string topic)
    {
        if (_client is not { IsConnected: true })
        {
            ErrorOccurred?.Invoke("MQTT 브로커에 연결되어 있지 않습니다.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(topic))
        {
            return false;
        }

        try
        {
            await _client.UnsubscribeAsync(topic.Trim());
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"구독 해제 실패 ({topic}): {ex.Message}");
            return false;
        }
    }

    public async Task<bool> PublishAsync(
        string topic,
        string payload,
        MqttQualityOfServiceLevel qos,
        bool retain)
    {
        if (_client is not { IsConnected: true })
        {
            ErrorOccurred?.Invoke("MQTT 브로커에 연결되어 있지 않습니다.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(topic))
        {
            ErrorOccurred?.Invoke("발행할 토픽을 입력해 주세요.");
            return false;
        }

        try
        {
            var message = new MqttApplicationMessageBuilder()
                .WithTopic(topic.Trim())
                .WithPayload(payload ?? string.Empty)
                .WithQualityOfServiceLevel(qos)
                .WithRetainFlag(retain)
                .Build();

            await _client.PublishAsync(message);
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"발행 실패 ({topic}): {ex.Message}");
            return false;
        }
    }

    private Task OnApplicationMessageReceivedAsync(MqttApplicationMessageReceivedEventArgs args)
    {
        string topic = args.ApplicationMessage.Topic;
        var qos = args.ApplicationMessage.QualityOfServiceLevel;
        bool retain = args.ApplicationMessage.Retain;
        byte[] payloadBytes = args.ApplicationMessage.PayloadSegment.ToArray();
        string payload = payloadBytes.Length > 0 ? Encoding.UTF8.GetString(payloadBytes) : string.Empty;

        MessageReceived?.Invoke(topic, qos, payload, retain);
        return Task.CompletedTask;
    }

    private Task OnDisconnectedAsync(MqttClientDisconnectedEventArgs args)
    {
        if (!_manualDisconnect)
        {
            string reason = args.Exception?.Message ?? args.Reason.ToString();
            ErrorOccurred?.Invoke($"MQTT 연결이 끊어졌습니다: {reason}");
            ConnectionChanged?.Invoke(false, "Disconnected");
        }
        return Task.CompletedTask;
    }

    private async Task CleanupClientAsync()
    {
        if (_client is null) return;

        var client = _client;
        _client = null;

        client.ApplicationMessageReceivedAsync -= OnApplicationMessageReceivedAsync;
        client.DisconnectedAsync -= OnDisconnectedAsync;

        try
        {
            if (client.IsConnected)
            {
                await client.DisconnectAsync();
            }
        }
        catch
        {
            // Ignore disconnect errors during cleanup
        }

        client.Dispose();
    }

    private static X509Certificate2Collection LoadCaCertificates(string path)
    {
        var collection = new X509Certificate2Collection();
        if (path.EndsWith(".pem", StringComparison.OrdinalIgnoreCase) ||
            path.EndsWith(".crt", StringComparison.OrdinalIgnoreCase))
        {
            collection.ImportFromPemFile(path);
            if (collection.Count > 0) return collection;
        }

        collection.Add(new X509Certificate2(path));
        return collection;
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _manualDisconnect = true;

        if (_client is not null)
        {
            var client = _client;
            _client = null;
            client.ApplicationMessageReceivedAsync -= OnApplicationMessageReceivedAsync;
            client.DisconnectedAsync -= OnDisconnectedAsync;
            try
            {
                if (client.IsConnected)
                {
                    client.DisconnectAsync().GetAwaiter().GetResult();
                }
            }
            catch
            {
                // Ignore cleanup errors on exit
            }
            client.Dispose();
        }
    }
}
