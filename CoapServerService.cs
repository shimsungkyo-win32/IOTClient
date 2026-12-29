using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace IoTClient;

public sealed record CoapResource(string Path, string Value, int ContentFormat = 50);

public sealed record CoapServerObserver(string Key, IPEndPoint EndPoint, byte[] Token, string Path);

public sealed class CoapServerService : IDisposable
{
    private UdpClient? _udpClient;
    private CancellationTokenSource? _cts;
    private Task? _listenTask;
    private bool _disposed;

    private readonly ConcurrentDictionary<string, CoapResource> _resources = new(StringComparer.Ordinal);
    private readonly ConcurrentDictionary<string, CoapServerObserver> _observers = new(StringComparer.Ordinal);

    private int _messageIdCounter = Random.Shared.Next(1, 60000);
    private int _observeSequence = 1;

    public bool IsRunning => _udpClient is not null;

    public event Action<bool, string>? ServerStateChanged;
    public event Action<string, string>? RequestReceived;
    public event Action<string>? ObserverListChanged;
    public event Action<string>? ResourcesChanged;
    public event Action<string>? ErrorOccurred;

    public CoapServerService()
    {
        SeedDefaultResources();
    }

    private void SeedDefaultResources()
    {
        _resources["/test"] = new CoapResource("/test", "hello coap", 0);
        _resources["/sensor/temp"] = new CoapResource("/sensor/temp", "{\"temp\": 24.5, \"unit\": \"C\"}", 50);
        _resources["/pump"] = new CoapResource("/pump", "{\"pump\": \"OFF\"}", 50);
    }

    public IReadOnlyList<CoapResource> GetResources() =>
        _resources.Values.OrderBy(r => r.Path, StringComparer.OrdinalIgnoreCase).ToList();

    public IReadOnlyList<string> GetObservers() =>
        _observers.Values
            .Select(o => $"{o.EndPoint} -> {o.Path} (token={FormatToken(o.Token)})")
            .OrderBy(s => s, StringComparer.OrdinalIgnoreCase)
            .ToList();

    public Task<bool> StartAsync(int port)
    {
        if (_disposed) return Task.FromResult(false);

        if (port is < 1 or > 65535)
        {
            ErrorOccurred?.Invoke("유효한 포트 번호(1~65535)를 입력해 주세요.");
            return Task.FromResult(false);
        }

        Stop();

        try
        {
            _udpClient = new UdpClient(new IPEndPoint(IPAddress.Any, port));
            _cts = new CancellationTokenSource();
            var ct = _cts.Token;
            var client = _udpClient;

            _listenTask = Task.Run(() => ListenLoopAsync(client, ct), ct);

            string ipHint = MqttBrokerService.GetLocalIpHint();
            ServerStateChanged?.Invoke(true, $"Running ({ipHint}:{port})");
            return Task.FromResult(true);
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"로컬 CoAP 서버 시작 실패 (Port {port}): {ex.Message}");
            Stop();
            return Task.FromResult(false);
        }
    }

    public void Stop()
    {
        bool wasRunning = _udpClient is not null;

        try
        {
            _cts?.Cancel();
        }
        catch
        {
            // Ignore cancel errors
        }

        _cts?.Dispose();
        _cts = null;

        _udpClient?.Dispose();
        _udpClient = null;
        _listenTask = null;

        _observers.Clear();
        ObserverListChanged?.Invoke("cleared");

        if (wasRunning)
        {
            ServerStateChanged?.Invoke(false, "Stopped");
        }
    }

    public async Task<int> SetResourceAndNotifyAsync(string rawPath, string value, int contentFormat = 50)
    {
        string path = NormalizePath(rawPath);
        _resources[path] = new CoapResource(path, value, contentFormat);
        ResourcesChanged?.Invoke(path);

        return await NotifyObserversAsync(path, value, contentFormat);
    }

    public async Task<int> NotifyObserversAsync(string rawPath, string value, int contentFormat = 50)
    {
        if (_udpClient is not { } client) return 0;

        string path = NormalizePath(rawPath);
        var targets = _observers.Values.Where(o => string.Equals(o.Path, path, StringComparison.Ordinal)).ToList();
        if (targets.Count == 0) return 0;

        uint seq = (uint)(Interlocked.Increment(ref _observeSequence) & 0xFFFFFF);
        byte[] payloadBytes = Encoding.UTF8.GetBytes(value ?? string.Empty);

        int sent = 0;
        foreach (var obs in targets)
        {
            try
            {
                var options = new List<CoapOption>
                {
                    new(6, EncodeUint(seq)),
                    new(12, EncodeUint((uint)contentFormat))
                };

                ushort mid = NextMessageId();
                var notifyPacket = new CoapPacket(
                    1,
                    CoapMessageType.NonConfirmable,
                    0x45, // 2.05 Content
                    mid,
                    obs.Token,
                    options,
                    payloadBytes);

                byte[] encoded = CoapService.EncodePacket(notifyPacket);
                await client.SendAsync(encoded, encoded.Length, obs.EndPoint);
                RequestReceived?.Invoke("TX", $"[{obs.EndPoint}] NOTIFY {path} token={FormatToken(obs.Token)} seq={seq} mid={mid}");
                sent++;
            }
            catch (Exception ex)
            {
                ErrorOccurred?.Invoke($"Observe 알림 전송 실패 ({obs.EndPoint}): {ex.Message}");
            }
        }

        return sent;
    }

    private async Task ListenLoopAsync(UdpClient client, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var result = await client.ReceiveAsync(ct);
                var packet = CoapService.DecodePacket(result.Buffer);
                if (packet is null) continue;

                await HandlePacketAsync(client, result.RemoteEndPoint, packet);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (SocketException ex) when (ex.SocketErrorCode == SocketError.ConnectionReset)
            {
                // Ignore ICMP Port Unreachable on Windows UDP sockets
            }
            catch (Exception ex)
            {
                if (!ct.IsCancellationRequested)
                {
                    ErrorOccurred?.Invoke($"CoAP 서버 수신 오류: {ex.Message}");
                }
            }
        }
    }

    private async Task HandlePacketAsync(UdpClient client, IPEndPoint remote, CoapPacket request)
    {
        // CoAP Ping (CON Empty 0.00) -> RST Empty 0.00
        if (request.Code == 0x00)
        {
            if (request.Type == CoapMessageType.Confirmable)
            {
                var rst = new CoapPacket(1, CoapMessageType.Reset, 0x00, request.MessageId, [], [], []);
                byte[] rstBytes = CoapService.EncodePacket(rst);
                await client.SendAsync(rstBytes, rstBytes.Length, remote);
                RequestReceived?.Invoke("RX", $"[{remote}] PING (CON Empty) -> RST");
            }
            return;
        }

        string path = ExtractPath(request);
        var responseType = request.Type == CoapMessageType.Confirmable
            ? CoapMessageType.Acknowledgement
            : CoapMessageType.NonConfirmable;

        switch ((CoapMethod)request.Code)
        {
            case CoapMethod.Get:
                await HandleGetAsync(client, remote, request, responseType, path);
                break;

            case CoapMethod.Post:
            case CoapMethod.Put:
                await HandleWriteAsync(client, remote, request, responseType, path);
                break;

            case CoapMethod.Delete:
                await HandleDeleteAsync(client, remote, request, responseType, path);
                break;

            default:
                await SendResponseAsync(client, remote, responseType, 0x85, request.MessageId, request.Token, [], "Method Not Allowed", 0);
                RequestReceived?.Invoke("ERR", $"[{remote}] 지원하지 않는 코드: {request.CodeString} {path}");
                break;
        }
    }

    private async Task HandleGetAsync(
        UdpClient client,
        IPEndPoint remote,
        CoapPacket request,
        CoapMessageType responseType,
        string path)
    {
        // Discovery endpoint
        string tokenText = FormatToken(request.Token);

        if (string.Equals(path, "/.well-known/core", StringComparison.OrdinalIgnoreCase))
        {
            string links = string.Join(",", _resources.Values
                .OrderBy(r => r.Path, StringComparer.OrdinalIgnoreCase)
                .Select(r => $"<{r.Path}>;ct={r.ContentFormat}"));
            await SendResponseAsync(client, remote, responseType, 0x45, request.MessageId, request.Token, [], links, 40);
            RequestReceived?.Invoke("RX", $"[{remote}] GET {path} token={tokenText} -> 2.05 Content ({links})");
            return;
        }

        uint? observeOpt = request.ObserveSequence;
        if (observeOpt.HasValue && request.Token.Length > 0)
        {
            string obsKey = $"{remote}|{path}";
            if (observeOpt.Value == 0)
            {
                bool replaced = _observers.TryGetValue(obsKey, out var existing);
                _observers[obsKey] = new CoapServerObserver(obsKey, remote, request.Token, path);
                ObserverListChanged?.Invoke(obsKey);
                RequestReceived?.Invoke("OBS", replaced && existing is not null
                    ? $"[{remote}] Observe 갱신(중복 방지): {path} token={FormatToken(existing.Token)} -> {tokenText}"
                    : $"[{remote}] Observe 등록: {path} token={tokenText}");
            }
            else if (observeOpt.Value == 1)
            {
                _observers.TryRemove(obsKey, out _);
                ObserverListChanged?.Invoke(obsKey);
                RequestReceived?.Invoke("OBS", $"[{remote}] Observe 해제: {path} token={tokenText}");
            }
        }

        if (_resources.TryGetValue(path, out var resource))
        {
            var extraOptions = new List<CoapOption>();
            string seqText = string.Empty;
            if (observeOpt == 0 && request.Token.Length > 0)
            {
                uint seq = (uint)(Interlocked.Increment(ref _observeSequence) & 0xFFFFFF);
                extraOptions.Add(new CoapOption(6, EncodeUint(seq)));
                seqText = $" seq={seq}";
            }

            await SendResponseAsync(client, remote, responseType, 0x45, request.MessageId, request.Token, extraOptions, resource.Value, resource.ContentFormat);
            RequestReceived?.Invoke("RX", $"[{remote}] GET {path} token={tokenText}{seqText} -> 2.05 Content {resource.Value}");
        }
        else
        {
            await SendResponseAsync(client, remote, responseType, 0x84, request.MessageId, request.Token, [], $"Not Found: {path}", 0);
            RequestReceived?.Invoke("RX", $"[{remote}] GET {path} token={tokenText} -> 4.04 Not Found");
        }
    }

    private async Task HandleWriteAsync(
        UdpClient client,
        IPEndPoint remote,
        CoapPacket request,
        CoapMessageType responseType,
        string path)
    {
        string method = ((CoapMethod)request.Code).ToString().ToUpperInvariant();
        string payload = request.PayloadText;
        int format = request.ContentFormat ?? (payload.TrimStart().StartsWith('{') || payload.TrimStart().StartsWith('[') ? 50 : 0);

        bool existed = _resources.ContainsKey(path);
        _resources[path] = new CoapResource(path, payload, format);
        ResourcesChanged?.Invoke(path);

        byte respCode = existed ? (byte)0x44 : (byte)0x41; // 2.04 Changed / 2.01 Created
        string respLabel = existed ? "2.04 Changed" : "2.01 Created";

        await SendResponseAsync(client, remote, responseType, respCode, request.MessageId, request.Token, [], payload, format);
        RequestReceived?.Invoke("RX", $"[{remote}] {method} {path} token={FormatToken(request.Token)} -> {respLabel} {payload}");

        // Push updates to any observers watching this path
        await NotifyObserversAsync(path, payload, format);
    }

    private async Task HandleDeleteAsync(
        UdpClient client,
        IPEndPoint remote,
        CoapPacket request,
        CoapMessageType responseType,
        string path)
    {
        if (_resources.TryRemove(path, out _))
        {
            ResourcesChanged?.Invoke(path);
            await SendResponseAsync(client, remote, responseType, 0x42, request.MessageId, request.Token, [], string.Empty, 0);
            RequestReceived?.Invoke("RX", $"[{remote}] DELETE {path} token={FormatToken(request.Token)} -> 2.02 Deleted");
        }
        else
        {
            await SendResponseAsync(client, remote, responseType, 0x84, request.MessageId, request.Token, [], $"Not Found: {path}", 0);
            RequestReceived?.Invoke("RX", $"[{remote}] DELETE {path} token={FormatToken(request.Token)} -> 4.04 Not Found");
        }
    }

    private static async Task SendResponseAsync(
        UdpClient client,
        IPEndPoint remote,
        CoapMessageType type,
        byte code,
        ushort mid,
        byte[] token,
        List<CoapOption> extraOptions,
        string payload,
        int contentFormat)
    {
        var options = new List<CoapOption>(extraOptions);
        byte[] payloadBytes = !string.IsNullOrEmpty(payload) ? Encoding.UTF8.GetBytes(payload) : [];
        if (payloadBytes.Length > 0)
        {
            options.Add(new CoapOption(12, EncodeUint((uint)contentFormat)));
        }

        var response = new CoapPacket(1, type, code, mid, token, options, payloadBytes);
        byte[] encoded = CoapService.EncodePacket(response);
        await client.SendAsync(encoded, encoded.Length, remote);
    }

    private static string ExtractPath(CoapPacket packet)
    {
        var segments = packet.Options
            .Where(o => o.Number == 11)
            .Select(o => Encoding.UTF8.GetString(o.Value));

        string joined = string.Join("/", segments);
        return string.IsNullOrEmpty(joined) ? "/" : "/" + joined;
    }

    private static string FormatToken(byte[] token) =>
        token.Length == 0 ? "-" : Convert.ToHexString(token);

    private static string NormalizePath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "/";
        string trimmed = path.Trim();
        return trimmed.StartsWith('/') ? trimmed : "/" + trimmed;
    }

    private ushort NextMessageId()
    {
        return (ushort)(Interlocked.Increment(ref _messageIdCounter) & 0xFFFF);
    }

    private static byte[] EncodeUint(uint value)
    {
        if (value == 0) return [];
        if (value <= 0xFF) return [(byte)value];
        if (value <= 0xFFFF) return [(byte)(value >> 8), (byte)(value & 0xFF)];
        if (value <= 0xFFFFFF) return [(byte)(value >> 16), (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF)];
        return [(byte)(value >> 24), (byte)((value >> 16) & 0xFF), (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF)];
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Stop();
    }
}
