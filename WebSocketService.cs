using System.Net.WebSockets;
using System.Text;

namespace IoTClient;

public sealed class WebSocketService : IDisposable
{
    private ClientWebSocket? _socket;
    private CancellationTokenSource? _cts;
    private Task? _receiveTask;
    private bool _disposed;

    public bool IsConnected => _socket?.State == WebSocketState.Open;

    public event Action<bool, string>? ConnectionStateChanged;
    public event Action<string, string>? LogMessage;

    public async Task<bool> ConnectAsync(string url, bool ignoreSslErrors = false, int timeoutMs = 10000)
    {
        if (_disposed) return false;

        await DisconnectAsync();

        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != "ws" && uri.Scheme != "wss"))
        {
            LogMessage?.Invoke("ERR", "유효한 ws:// 또는 wss:// URL을 입력해 주세요.");
            return false;
        }

        try
        {
            _socket = new ClientWebSocket();
            if (ignoreSslErrors)
            {
                _socket.Options.RemoteCertificateValidationCallback = (_, _, _, _) => true;
            }

            _cts = new CancellationTokenSource();
            using var connectCts = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
            connectCts.CancelAfter(Math.Clamp(timeoutMs, 1000, 60000));

            LogMessage?.Invoke("SYS", $"연결 시도: {uri}");
            await _socket.ConnectAsync(uri, connectCts.Token);

            ConnectionStateChanged?.Invoke(true, "Connected");
            LogMessage?.Invoke("SYS", "WebSocket 연결 성공");

            _receiveTask = Task.Run(() => ReceiveLoopAsync(_socket, _cts.Token));
            return true;
        }
        catch (Exception ex)
        {
            LogMessage?.Invoke("ERR", $"연결 실패: {ex.Message}");
            await DisconnectAsync();
            return false;
        }
    }

    public async Task<bool> SendAsync(string message)
    {
        if (_socket is not { State: WebSocketState.Open } socket)
        {
            LogMessage?.Invoke("ERR", "먼저 WebSocket에 연결해 주세요.");
            return false;
        }

        try
        {
            byte[] bytes = Encoding.UTF8.GetBytes(message ?? string.Empty);
            await socket.SendAsync(bytes, WebSocketMessageType.Text, true, _cts?.Token ?? CancellationToken.None);
            LogMessage?.Invoke("TX", message ?? string.Empty);
            return true;
        }
        catch (Exception ex)
        {
            LogMessage?.Invoke("ERR", $"전송 실패: {ex.Message}");
            return false;
        }
    }

    public async Task DisconnectAsync()
    {
        var socket = _socket;
        var cts = _cts;
        _socket = null;
        _cts = null;

        bool wasConnected = socket?.State is WebSocketState.Open or WebSocketState.Connecting;

        if (cts is not null)
        {
            await cts.CancelAsync();
        }

        if (socket is not null)
        {
            try
            {
                if (socket.State is WebSocketState.Open or WebSocketState.CloseReceived)
                {
                    using var closeCts = new CancellationTokenSource(2000);
                    await socket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Client disconnect", closeCts.Token);
                }
            }
            catch
            {
                // Ignore close errors
            }
            finally
            {
                socket.Dispose();
            }
        }

        if (_receiveTask is not null)
        {
            try { await _receiveTask; } catch { }
            _receiveTask = null;
        }

        cts?.Dispose();

        if (wasConnected)
        {
            ConnectionStateChanged?.Invoke(false, "Disconnected");
            LogMessage?.Invoke("SYS", "WebSocket 연결 종료");
        }
    }

    private async Task ReceiveLoopAsync(ClientWebSocket socket, CancellationToken ct)
    {
        byte[] buffer = new byte[8192];
        using var ms = new MemoryStream();

        try
        {
            while (!ct.IsCancellationRequested && socket.State == WebSocketState.Open)
            {
                ms.SetLength(0);
                WebSocketReceiveResult result;
                do
                {
                    result = await socket.ReceiveAsync(buffer, ct);
                    if (result.MessageType == WebSocketMessageType.Close)
                    {
                        ConnectionStateChanged?.Invoke(false, "Disconnected");
                        LogMessage?.Invoke("SYS", $"서버에서 연결 종료 ({result.CloseStatus})");
                        return;
                    }

                    ms.Write(buffer, 0, result.Count);
                }
                while (!result.EndOfMessage);

                string text = Encoding.UTF8.GetString(ms.ToArray());
                LogMessage?.Invoke("RX", text);
            }
        }
        catch (OperationCanceledException)
        {
            // Normal shutdown
        }
        catch (Exception ex)
        {
            if (!ct.IsCancellationRequested)
            {
                LogMessage?.Invoke("ERR", $"수신 오류: {ex.Message}");
                ConnectionStateChanged?.Invoke(false, "Disconnected");
            }
        }
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        try { _cts?.Cancel(); } catch { }
        _socket?.Dispose();
        _cts?.Dispose();
    }
}
