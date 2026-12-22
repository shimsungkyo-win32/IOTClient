using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Text;
using MQTTnet;
using MQTTnet.Protocol;
using MQTTnet.Server;

namespace IoTClient;

public sealed class MqttBrokerService : IDisposable
{
    private MqttServer? _server;
    private bool _disposed;
    private string? _requiredUsername;
    private string? _requiredPassword;

    public bool IsRunning => _server?.IsStarted ?? false;

    public event Action<string>? ClientConnected;
    public event Action<string>? ClientDisconnected;
    public event Action<string, string, MqttQualityOfServiceLevel, string, bool>? MessagePublished;
    public event Action<bool, string>? ServerStateChanged;
    public event Action<string>? ErrorOccurred;

    public static string[] GetLocalIpAddresses()
    {
        try
        {
            var ips = NetworkInterface.GetAllNetworkInterfaces()
                .Where(ni =>
                    ni.OperationalStatus == OperationalStatus.Up &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Loopback &&
                    ni.NetworkInterfaceType != NetworkInterfaceType.Tunnel &&
                    !ni.Description.Contains("Virtual", StringComparison.OrdinalIgnoreCase) &&
                    !ni.Description.Contains("Hyper-V", StringComparison.OrdinalIgnoreCase) &&
                    !ni.Description.Contains("WSL", StringComparison.OrdinalIgnoreCase) &&
                    !ni.Description.Contains("VMware", StringComparison.OrdinalIgnoreCase))
                .SelectMany(ni => ni.GetIPProperties().UnicastAddresses)
                .Where(ua => ua.Address.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ua.Address))
                .Select(ua => ua.Address.ToString())
                .Distinct()
                .ToArray();

            if (ips.Length > 0) return ips;

            var host = Dns.GetHostEntry(Dns.GetHostName());
            var fallback = host.AddressList
                .Where(ip => ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip))
                .Select(ip => ip.ToString())
                .Distinct()
                .ToArray();

            return fallback.Length > 0 ? fallback : ["127.0.0.1"];
        }
        catch
        {
            return ["127.0.0.1"];
        }
    }

    public static string GetLocalIpHint()
    {
        return GetLocalIpAddresses()[0];
    }

    public async Task<bool> StartAsync(int port, string? username = null, string? password = null)
    {
        if (_disposed) return false;

        await StopAsync();

        _requiredUsername = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        _requiredPassword = password ?? string.Empty;

        try
        {
            var options = new MqttServerOptionsBuilder()
                .WithDefaultEndpoint()
                .WithDefaultEndpointPort(port)
                .Build();

            var server = new MqttFactory().CreateMqttServer(options);
            _server = server;

            server.ValidatingConnectionAsync += OnValidatingConnectionAsync;
            server.ClientConnectedAsync += OnClientConnectedAsync;
            server.ClientDisconnectedAsync += OnClientDisconnectedAsync;
            server.InterceptingPublishAsync += OnInterceptingPublishAsync;

            await server.StartAsync();

            string ipHint = GetLocalIpHint();
            ServerStateChanged?.Invoke(true, $"Running ({ipHint}:{port})");
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"로컬 브로커 시작 실패 (Port {port}): {ex.Message}");
            await CleanupServerAsync();
            ServerStateChanged?.Invoke(false, "Stopped");
            return false;
        }
    }

    public async Task StopAsync()
    {
        if (_server is null) return;

        try
        {
            if (_server.IsStarted)
            {
                await _server.StopAsync();
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"로컬 브로커 중지 중 오류: {ex.Message}");
        }
        finally
        {
            await CleanupServerAsync();
            ServerStateChanged?.Invoke(false, "Stopped");
        }
    }

    public async Task<bool> PublishFromServerAsync(
        string topic,
        string payload,
        MqttQualityOfServiceLevel qos,
        bool retain)
    {
        if (_server is not { IsStarted: true })
        {
            ErrorOccurred?.Invoke("로컬 브로커가 실행 중이 아닙니다.");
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

            await _server.InjectApplicationMessage(new InjectedMqttApplicationMessage(message)
            {
                SenderClientId = "LocalBroker"
            });

            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"브로커 발행 실패 ({topic}): {ex.Message}");
            return false;
        }
    }

    private Task OnValidatingConnectionAsync(ValidatingConnectionEventArgs args)
    {
        if (_requiredUsername is not null)
        {
            if (!string.Equals(args.UserName, _requiredUsername, StringComparison.Ordinal) ||
                !string.Equals(args.Password ?? string.Empty, _requiredPassword, StringComparison.Ordinal))
            {
                args.ReasonCode = MqttConnectReasonCode.BadUserNameOrPassword;
                ErrorOccurred?.Invoke($"인증 실패 거부됨: ClientId={args.ClientId}, User={args.UserName}");
            }
        }

        return Task.CompletedTask;
    }

    private Task OnClientConnectedAsync(ClientConnectedEventArgs args)
    {
        string info = $"{args.ClientId} ({args.Endpoint})";
        ClientConnected?.Invoke(info);
        return Task.CompletedTask;
    }

    private Task OnClientDisconnectedAsync(ClientDisconnectedEventArgs args)
    {
        string info = $"{args.ClientId} ({args.DisconnectType})";
        ClientDisconnected?.Invoke(info);
        return Task.CompletedTask;
    }

    private Task OnInterceptingPublishAsync(InterceptingPublishEventArgs args)
    {
        string clientId = string.IsNullOrEmpty(args.ClientId) ? "LocalBroker" : args.ClientId;
        string topic = args.ApplicationMessage.Topic;
        var qos = args.ApplicationMessage.QualityOfServiceLevel;
        bool retain = args.ApplicationMessage.Retain;
        byte[] bytes = args.ApplicationMessage.PayloadSegment.ToArray();
        string payload = bytes.Length > 0 ? Encoding.UTF8.GetString(bytes) : string.Empty;

        MessagePublished?.Invoke(clientId, topic, qos, payload, retain);
        return Task.CompletedTask;
    }

    private async Task CleanupServerAsync()
    {
        if (_server is null) return;

        var server = _server;
        _server = null;

        server.ValidatingConnectionAsync -= OnValidatingConnectionAsync;
        server.ClientConnectedAsync -= OnClientConnectedAsync;
        server.ClientDisconnectedAsync -= OnClientDisconnectedAsync;
        server.InterceptingPublishAsync -= OnInterceptingPublishAsync;

        try
        {
            if (server.IsStarted)
            {
                await server.StopAsync();
            }
        }
        catch
        {
            // Ignore cleanup errors
        }

        server.Dispose();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        if (_server is not null)
        {
            var server = _server;
            _server = null;
            server.ValidatingConnectionAsync -= OnValidatingConnectionAsync;
            server.ClientConnectedAsync -= OnClientConnectedAsync;
            server.ClientDisconnectedAsync -= OnClientDisconnectedAsync;
            server.InterceptingPublishAsync -= OnInterceptingPublishAsync;

            try
            {
                if (server.IsStarted)
                {
                    server.StopAsync().GetAwaiter().GetResult();
                }
            }
            catch
            {
                // Ignore cleanup errors on exit
            }

            server.Dispose();
        }
    }
}
