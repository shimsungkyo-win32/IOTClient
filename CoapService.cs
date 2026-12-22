using System.Collections.Concurrent;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace IoTClient;

public enum CoapMessageType : byte
{
    Confirmable = 0,
    NonConfirmable = 1,
    Acknowledgement = 2,
    Reset = 3
}

public enum CoapMethod : byte
{
    Empty = 0,
    Get = 1,
    Post = 2,
    Put = 3,
    Delete = 4
}

public sealed record CoapOption(int Number, byte[] Value);

public sealed record CoapPacket(
    byte Version,
    CoapMessageType Type,
    byte Code,
    ushort MessageId,
    byte[] Token,
    List<CoapOption> Options,
    byte[] Payload)
{
    public string CodeString => $"{Code >> 5}.{Code & 0x1F:D2}";

    public string CodeDescription => Code switch
    {
        0x00 => "Empty",
        0x01 => "GET",
        0x02 => "POST",
        0x03 => "PUT",
        0x04 => "DELETE",
        0x41 => "2.01 Created",
        0x42 => "2.02 Deleted",
        0x43 => "2.03 Valid",
        0x44 => "2.04 Changed",
        0x45 => "2.05 Content",
        0x5F => "2.31 Continue",
        0x80 => "4.00 Bad Request",
        0x81 => "4.01 Unauthorized",
        0x82 => "4.02 Bad Option",
        0x83 => "4.03 Forbidden",
        0x84 => "4.04 Not Found",
        0x85 => "4.05 Method Not Allowed",
        0x86 => "4.06 Not Acceptable",
        0x8C => "4.12 Precondition Failed",
        0x8D => "4.13 Request Entity Too Large",
        0x8F => "4.15 Unsupported Content-Format",
        0xA0 => "5.00 Internal Server Error",
        0xA1 => "5.01 Not Implemented",
        0xA2 => "5.02 Bad Gateway",
        0xA3 => "5.03 Service Unavailable",
        0xA4 => "5.04 Gateway Timeout",
        0xA5 => "5.05 Proxying Not Supported",
        _ => CodeString
    };

    public string PayloadText => Payload.Length > 0 ? Encoding.UTF8.GetString(Payload) : string.Empty;

    public int? ContentFormat
    {
        get
        {
            var opt = Options.FirstOrDefault(o => o.Number == 12);
            return opt is null ? null : (int)DecodeUint(opt.Value);
        }
    }

    public uint? ObserveSequence
    {
        get
        {
            var opt = Options.FirstOrDefault(o => o.Number == 6);
            return opt is null ? null : DecodeUint(opt.Value);
        }
    }

    private static uint DecodeUint(byte[] bytes)
    {
        uint value = 0;
        foreach (byte b in bytes)
        {
            value = (value << 8) | b;
        }
        return value;
    }
}

public sealed record CoapObserveEntry(string Key, string Host, int Port, string Path, byte[] Token);

public sealed class CoapService : IDisposable
{
    private UdpClient? _udpClient;
    private CancellationTokenSource? _receiveCts;
    private Task? _receiveTask;
    private readonly SemaphoreSlim _socketLock = new(1, 1);

    private readonly ConcurrentDictionary<string, TaskCompletionSource<CoapPacket>> _pendingByToken = new();
    private readonly ConcurrentDictionary<ushort, TaskCompletionSource<CoapPacket>> _pendingByMid = new();
    private readonly ConcurrentDictionary<string, CoapObserveEntry> _observationsByToken = new();
    private readonly ConcurrentDictionary<string, string> _tokenByObserveKey = new();

    private int _messageIdCounter = Random.Shared.Next(1, 60000);
    private bool _disposed;

    public event Action<string, CoapPacket>? NotificationReceived;
    public event Action<string>? ErrorOccurred;

    public IReadOnlyCollection<string> ActiveObservations =>
        _tokenByObserveKey.Keys.OrderBy(k => k, StringComparer.OrdinalIgnoreCase).ToArray();

    public async Task<CoapPacket?> SendRequestAsync(
        string host,
        int port,
        CoapMethod method,
        CoapMessageType type,
        string pathAndQuery,
        string payload,
        int? contentFormat,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default)
    {
        if (_disposed) return null;

        if (string.IsNullOrWhiteSpace(host))
        {
            ErrorOccurred?.Invoke("CoAP Host를 입력해 주세요.");
            return null;
        }

        if (port is < 1 or > 65535)
        {
            ErrorOccurred?.Invoke("유효한 CoAP 포트 번호(1~65535)를 입력해 주세요.");
            return null;
        }

        try
        {
            var endpoint = await ResolveEndpointAsync(host.Trim(), port);
            EnsureReceiverStarted(endpoint.AddressFamily);

            byte[] token = GenerateToken();
            string tokenKey = Convert.ToHexString(token);
            ushort mid = NextMessageId();

            var options = BuildUriOptions(pathAndQuery, host.Trim(), port, endpoint.Address);
            if (contentFormat.HasValue && (method == CoapMethod.Post || method == CoapMethod.Put || !string.IsNullOrEmpty(payload)))
            {
                options.Add(new CoapOption(12, EncodeUint((uint)contentFormat.Value)));
            }

            byte[] payloadBytes = (method is CoapMethod.Post or CoapMethod.Put) && !string.IsNullOrEmpty(payload)
                ? Encoding.UTF8.GetBytes(payload)
                : [];

            var packet = new CoapPacket(1, type, (byte)method, mid, token, options, payloadBytes);
            byte[] encoded = EncodePacket(packet);

            var tcs = new TaskCompletionSource<CoapPacket>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingByToken[tokenKey] = tcs;

            try
            {
                await _udpClient!.SendAsync(encoded, encoded.Length, endpoint);

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(Math.Max(500, timeoutMs));

                using var reg = cts.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task;
            }
            catch (OperationCanceledException)
            {
                ErrorOccurred?.Invoke($"CoAP 응답 시간 초과 ({timeoutMs}ms): {host}:{port}{NormalizePath(pathAndQuery)}");
                return null;
            }
            finally
            {
                _pendingByToken.TryRemove(tokenKey, out _);
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"CoAP 요청 실패: {ex.Message}");
            return null;
        }
    }

    public async Task<CoapPacket?> PingAsync(
        string host,
        int port,
        int timeoutMs = 3000,
        CancellationToken cancellationToken = default)
    {
        if (_disposed) return null;

        if (string.IsNullOrWhiteSpace(host))
        {
            ErrorOccurred?.Invoke("CoAP Host를 입력해 주세요.");
            return null;
        }

        try
        {
            var endpoint = await ResolveEndpointAsync(host.Trim(), port);
            EnsureReceiverStarted(endpoint.AddressFamily);

            ushort mid = NextMessageId();
            var packet = new CoapPacket(1, CoapMessageType.Confirmable, (byte)CoapMethod.Empty, mid, [], [], []);
            byte[] encoded = EncodePacket(packet);

            var tcs = new TaskCompletionSource<CoapPacket>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingByMid[mid] = tcs;

            try
            {
                await _udpClient!.SendAsync(encoded, encoded.Length, endpoint);

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(Math.Max(500, timeoutMs));

                using var reg = cts.Token.Register(() => tcs.TrySetCanceled());
                return await tcs.Task;
            }
            catch (OperationCanceledException)
            {
                ErrorOccurred?.Invoke($"CoAP Ping 시간 초과 ({timeoutMs}ms): {host}:{port}");
                return null;
            }
            finally
            {
                _pendingByMid.TryRemove(mid, out _);
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"CoAP Ping 실패: {ex.Message}");
            return null;
        }
    }

    public async Task<CoapPacket?> StartObserveAsync(
        string host,
        int port,
        string pathAndQuery,
        int timeoutMs = 5000,
        CancellationToken cancellationToken = default)
    {
        if (_disposed) return null;

        if (string.IsNullOrWhiteSpace(host))
        {
            ErrorOccurred?.Invoke("CoAP Host를 입력해 주세요.");
            return null;
        }

        string normalizedPath = NormalizePath(pathAndQuery);
        string observeKey = $"{host.Trim()}:{port}{normalizedPath}";

        if (_tokenByObserveKey.ContainsKey(observeKey))
        {
            ErrorOccurred?.Invoke($"이미 Observe 중인 경로입니다: {observeKey}");
            return null;
        }

        try
        {
            var endpoint = await ResolveEndpointAsync(host.Trim(), port);
            EnsureReceiverStarted(endpoint.AddressFamily);

            byte[] token = GenerateToken();
            string tokenKey = Convert.ToHexString(token);
            ushort mid = NextMessageId();

            var options = BuildUriOptions(normalizedPath, host.Trim(), port, endpoint.Address);
            options.Add(new CoapOption(6, [])); // Observe = 0 (register, empty uint)

            var packet = new CoapPacket(1, CoapMessageType.Confirmable, (byte)CoapMethod.Get, mid, token, options, []);
            byte[] encoded = EncodePacket(packet);

            var entry = new CoapObserveEntry(observeKey, host.Trim(), port, normalizedPath, token);
            _observationsByToken[tokenKey] = entry;
            _tokenByObserveKey[observeKey] = tokenKey;

            var tcs = new TaskCompletionSource<CoapPacket>(TaskCreationOptions.RunContinuationsAsynchronously);
            _pendingByToken[tokenKey] = tcs;

            try
            {
                await _udpClient!.SendAsync(encoded, encoded.Length, endpoint);

                using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                cts.CancelAfter(Math.Max(500, timeoutMs));

                using var reg = cts.Token.Register(() => tcs.TrySetCanceled());
                var response = await tcs.Task;

                // Only keep observation active if server returned 2.xx success
                if ((response.Code >> 5) != 2)
                {
                    _observationsByToken.TryRemove(tokenKey, out _);
                    _tokenByObserveKey.TryRemove(observeKey, out _);
                }

                return response;
            }
            catch (OperationCanceledException)
            {
                _observationsByToken.TryRemove(tokenKey, out _);
                _tokenByObserveKey.TryRemove(observeKey, out _);
                ErrorOccurred?.Invoke($"CoAP Observe 등록 시간 초과 ({timeoutMs}ms): {observeKey}");
                return null;
            }
            finally
            {
                _pendingByToken.TryRemove(tokenKey, out _);
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"CoAP Observe 등록 실패: {ex.Message}");
            return null;
        }
    }

    public async Task<bool> StopObserveAsync(string observeKey)
    {
        if (string.IsNullOrWhiteSpace(observeKey)) return false;

        if (!_tokenByObserveKey.TryRemove(observeKey, out string? tokenKey))
        {
            return false;
        }

        if (!_observationsByToken.TryRemove(tokenKey, out var entry))
        {
            return false;
        }

        try
        {
            if (_udpClient is not null)
            {
                var endpoint = await ResolveEndpointAsync(entry.Host, entry.Port);
                ushort mid = NextMessageId();
                var options = BuildUriOptions(entry.Path, entry.Host, entry.Port, endpoint.Address);
                options.Add(new CoapOption(6, EncodeUint(1))); // Observe = 1 (deregister)

                var packet = new CoapPacket(1, CoapMessageType.Confirmable, (byte)CoapMethod.Get, mid, entry.Token, options, []);
                byte[] encoded = EncodePacket(packet);
                await _udpClient.SendAsync(encoded, encoded.Length, endpoint);
            }
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"CoAP Observe 해제 패킷 전송 오류: {ex.Message}");
            return true;
        }
    }

    public async Task StopAllObservationsAsync()
    {
        foreach (string key in _tokenByObserveKey.Keys.ToArray())
        {
            await StopObserveAsync(key);
        }
    }

    private void EnsureReceiverStarted(AddressFamily addressFamily)
    {
        _socketLock.Wait();
        try
        {
            if (_udpClient is not null && _udpClient.Client.AddressFamily == addressFamily)
            {
                return;
            }

            StopReceiverNoLock();

            _udpClient = addressFamily == AddressFamily.InterNetworkV6
                ? new UdpClient(0, AddressFamily.InterNetworkV6)
                : new UdpClient(0, AddressFamily.InterNetwork);

            _receiveCts = new CancellationTokenSource();
            var ct = _receiveCts.Token;
            var client = _udpClient;
            _receiveTask = Task.Run(() => ReceiveLoopAsync(client, ct), ct);
        }
        finally
        {
            _socketLock.Release();
        }
    }

    private void StopReceiverNoLock()
    {
        try
        {
            _receiveCts?.Cancel();
        }
        catch
        {
            // Ignore cancel errors
        }

        _receiveCts?.Dispose();
        _receiveCts = null;

        _udpClient?.Dispose();
        _udpClient = null;
        _receiveTask = null;
    }

    private async Task ReceiveLoopAsync(UdpClient client, CancellationToken ct)
    {
        while (!ct.IsCancellationRequested)
        {
            try
            {
                var result = await client.ReceiveAsync(ct);
                var packet = DecodePacket(result.Buffer);
                if (packet is null) continue;

                // Acknowledge Confirmable server-initiated messages (e.g. Observe notifications)
                if (packet.Type == CoapMessageType.Confirmable && packet.Code != (byte)CoapMethod.Empty)
                {
                    var ack = new CoapPacket(1, CoapMessageType.Acknowledgement, 0x00, packet.MessageId, [], [], []);
                    byte[] ackBytes = EncodePacket(ack);
                    await client.SendAsync(ackBytes, ackBytes.Length, result.RemoteEndPoint);
                }

                // Match Ping / Reset by Message ID
                if (_pendingByMid.TryRemove(packet.MessageId, out var midTcs))
                {
                    midTcs.TrySetResult(packet);
                    continue;
                }

                if (packet.Token.Length > 0)
                {
                    string tokenKey = Convert.ToHexString(packet.Token);

                    // Initial response for a pending request / observe registration
                    if (_pendingByToken.TryRemove(tokenKey, out var tokenTcs))
                    {
                        tokenTcs.TrySetResult(packet);
                        continue;
                    }

                    // Subsequent Observe notification
                    if (_observationsByToken.TryGetValue(tokenKey, out var entry))
                    {
                        NotificationReceived?.Invoke(entry.Key, packet);
                        continue;
                    }
                }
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
                // Windows UDP ICMP Port Unreachable (10054) - ignore so receive loop stays alive
            }
            catch (Exception ex)
            {
                if (!ct.IsCancellationRequested)
                {
                    ErrorOccurred?.Invoke($"CoAP 수신 오류: {ex.Message}");
                }
            }
        }
    }

    private ushort NextMessageId()
    {
        return (ushort)(Interlocked.Increment(ref _messageIdCounter) & 0xFFFF);
    }

    private static byte[] GenerateToken()
    {
        byte[] token = new byte[4];
        Random.Shared.NextBytes(token);
        return token;
    }

    private static string NormalizePath(string pathAndQuery)
    {
        if (string.IsNullOrWhiteSpace(pathAndQuery)) return "/";
        string trimmed = pathAndQuery.Trim();
        return trimmed.StartsWith('/') ? trimmed : "/" + trimmed;
    }

    private static async Task<IPEndPoint> ResolveEndpointAsync(string host, int port)
    {
        if (IPAddress.TryParse(host, out var ip))
        {
            return new IPEndPoint(ip, port);
        }

        var addresses = await Dns.GetHostAddressesAsync(host);
        var ipv4 = addresses.FirstOrDefault(a => a.AddressFamily == AddressFamily.InterNetwork);
        var chosen = ipv4 ?? addresses.FirstOrDefault()
            ?? throw new InvalidOperationException($"호스트 주소를 확인할 수 없습니다: {host}");

        return new IPEndPoint(chosen, port);
    }

    private static List<CoapOption> BuildUriOptions(string pathAndQuery, string host, int port, IPAddress resolvedIp)
    {
        var options = new List<CoapOption>();

        // Include Uri-Host when host is a DNS name (not an IP literal)
        if (!IPAddress.TryParse(host, out _) && !string.Equals(host, resolvedIp.ToString(), StringComparison.Ordinal))
        {
            options.Add(new CoapOption(3, Encoding.UTF8.GetBytes(host)));
        }

        string normalized = NormalizePath(pathAndQuery);
        string pathPart = normalized;
        string? queryPart = null;

        int qIdx = normalized.IndexOf('?');
        if (qIdx >= 0)
        {
            pathPart = normalized[..qIdx];
            queryPart = normalized[(qIdx + 1)..];
        }

        foreach (string seg in pathPart.Split('/', StringSplitOptions.RemoveEmptyEntries))
        {
            options.Add(new CoapOption(11, Encoding.UTF8.GetBytes(seg)));
        }

        if (!string.IsNullOrEmpty(queryPart))
        {
            foreach (string q in queryPart.Split('&', StringSplitOptions.RemoveEmptyEntries))
            {
                options.Add(new CoapOption(15, Encoding.UTF8.GetBytes(q)));
            }
        }

        return options;
    }

    public static byte[] EncodePacket(CoapPacket packet)
    {
        using var ms = new MemoryStream();

        byte tkl = (byte)(packet.Token.Length & 0x0F);
        byte firstByte = (byte)((1 << 6) | (((byte)packet.Type & 0x03) << 4) | tkl);
        ms.WriteByte(firstByte);
        ms.WriteByte(packet.Code);
        ms.WriteByte((byte)(packet.MessageId >> 8));
        ms.WriteByte((byte)(packet.MessageId & 0xFF));

        if (tkl > 0)
        {
            ms.Write(packet.Token, 0, tkl);
        }

        int prevOptionNumber = 0;
        foreach (var opt in packet.Options.OrderBy(o => o.Number))
        {
            int delta = opt.Number - prevOptionNumber;
            int length = opt.Value.Length;
            prevOptionNumber = opt.Number;

            WriteOptionHeader(ms, delta, length);
            if (length > 0)
            {
                ms.Write(opt.Value, 0, length);
            }
        }

        if (packet.Payload.Length > 0)
        {
            ms.WriteByte(0xFF);
            ms.Write(packet.Payload, 0, packet.Payload.Length);
        }

        return ms.ToArray();
    }

    private static void WriteOptionHeader(MemoryStream ms, int delta, int length)
    {
        byte deltaNibble = delta switch
        {
            < 13 => (byte)delta,
            < 269 => 13,
            _ => 14
        };

        byte lengthNibble = length switch
        {
            < 13 => (byte)length,
            < 269 => 13,
            _ => 14
        };

        ms.WriteByte((byte)((deltaNibble << 4) | lengthNibble));

        if (deltaNibble == 13)
        {
            ms.WriteByte((byte)(delta - 13));
        }
        else if (deltaNibble == 14)
        {
            int ext = delta - 269;
            ms.WriteByte((byte)(ext >> 8));
            ms.WriteByte((byte)(ext & 0xFF));
        }

        if (lengthNibble == 13)
        {
            ms.WriteByte((byte)(length - 13));
        }
        else if (lengthNibble == 14)
        {
            int ext = length - 269;
            ms.WriteByte((byte)(ext >> 8));
            ms.WriteByte((byte)(ext & 0xFF));
        }
    }

    public static CoapPacket? DecodePacket(byte[] data)
    {
        if (data.Length < 4) return null;

        byte version = (byte)((data[0] >> 6) & 0x03);
        if (version != 1) return null;

        var type = (CoapMessageType)((data[0] >> 4) & 0x03);
        int tkl = data[0] & 0x0F;
        if (tkl > 8 || data.Length < 4 + tkl) return null;

        byte code = data[1];
        ushort mid = (ushort)((data[2] << 8) | data[3]);

        byte[] token = tkl > 0 ? data[4..(4 + tkl)] : [];
        int index = 4 + tkl;

        var options = new List<CoapOption>();
        int currentOptionNumber = 0;

        while (index < data.Length)
        {
            byte b = data[index++];
            if (b == 0xFF)
            {
                break;
            }

            int delta = (b >> 4) & 0x0F;
            int length = b & 0x0F;

            if (delta == 13)
            {
                if (index >= data.Length) return null;
                delta = data[index++] + 13;
            }
            else if (delta == 14)
            {
                if (index + 1 >= data.Length) return null;
                delta = ((data[index] << 8) | data[index + 1]) + 269;
                index += 2;
            }
            else if (delta == 15)
            {
                return null;
            }

            if (length == 13)
            {
                if (index >= data.Length) return null;
                length = data[index++] + 13;
            }
            else if (length == 14)
            {
                if (index + 1 >= data.Length) return null;
                length = ((data[index] << 8) | data[index + 1]) + 269;
                index += 2;
            }
            else if (length == 15)
            {
                return null;
            }

            if (index + length > data.Length) return null;

            currentOptionNumber += delta;
            byte[] optValue = length > 0 ? data[index..(index + length)] : [];
            index += length;

            options.Add(new CoapOption(currentOptionNumber, optValue));
        }

        byte[] payload = index < data.Length ? data[index..] : [];
        return new CoapPacket(version, type, code, mid, token, options, payload);
    }

    private static byte[] EncodeUint(uint value)
    {
        if (value == 0) return [];
        if (value <= 0xFF) return [(byte)value];
        if (value <= 0xFFFF) return [(byte)(value >> 8), (byte)(value & 0xFF)];
        if (value <= 0xFFFFFF) return [(byte)(value >> 16), (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF)];
        return [(byte)(value >> 24), (byte)((value >> 16) & 0xFF), (byte)((value >> 8) & 0xFF), (byte)(value & 0xFF)];
    }

    public static string GetContentFormatName(int? format) => format switch
    {
        0 => "text/plain",
        40 => "application/link-format",
        41 => "application/xml",
        42 => "application/octet-stream",
        50 => "application/json",
        60 => "application/cbor",
        null => "-",
        _ => $"format({format})"
    };

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;

        _socketLock.Wait();
        try
        {
            StopReceiverNoLock();
        }
        finally
        {
            _socketLock.Release();
            _socketLock.Dispose();
        }
    }
}
