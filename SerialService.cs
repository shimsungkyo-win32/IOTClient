using System.IO.Ports;
using System.Text;

namespace IoTClient;

public sealed class SerialService : IDisposable
{
    private readonly object _syncLock = new();
    private readonly StringBuilder _rxBuffer = new();
    private readonly System.Timers.Timer _flushTimer;
    private SerialPort? _serialPort;
    private bool _disposed;

    public SerialService()
    {
        _flushTimer = new System.Timers.Timer(60) { AutoReset = false };
        _flushTimer.Elapsed += (_, _) => FlushRemainingBuffer();
    }

    public bool IsConnected
    {
        get
        {
            lock (_syncLock)
            {
                return _serialPort is { IsOpen: true };
            }
        }
    }

    public string? CurrentPortName
    {
        get
        {
            lock (_syncLock)
            {
                return _serialPort?.PortName;
            }
        }
    }

    public event Action<string>? DataReceived;
    public event Action<byte[]>? RawBytesReceived;
    public event Action<string>? ErrorOccurred;
    public event Action<bool, string?>? ConnectionChanged;

    public static string[] GetAvailablePorts()
    {
        return SerialPort.GetPortNames()
            .OrderBy(p => p, StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    public void Connect(string portName, int baudRate)
    {
        if (string.IsNullOrWhiteSpace(portName))
        {
            ErrorOccurred?.Invoke("COM 포트를 선택해 주세요.");
            return;
        }

        lock (_syncLock)
        {
            if (_disposed) return;
            ClosePortInternal(notify: false);

            try
            {
                var port = new SerialPort(portName, baudRate, Parity.None, 8, StopBits.One)
                {
                    Encoding = Encoding.UTF8,
                    NewLine = "\n",
                    ReadTimeout = 500,
                    WriteTimeout = 500,
                    DtrEnable = true
                };

                port.DataReceived += OnSerialDataReceived;
                port.ErrorReceived += OnSerialErrorReceived;
                port.Open();

                _serialPort = port;
                _rxBuffer.Clear();
            }
            catch (Exception ex)
            {
                ClosePortInternal(notify: false);
                ErrorOccurred?.Invoke($"시리얼 연결 실패 ({portName}): {ex.Message}");
                ConnectionChanged?.Invoke(false, null);
                return;
            }
        }

        ConnectionChanged?.Invoke(true, portName);
    }

    public void Disconnect()
    {
        bool wasConnected;
        lock (_syncLock)
        {
            wasConnected = _serialPort is { IsOpen: true };
            ClosePortInternal(notify: false);
        }

        if (wasConnected)
        {
            ConnectionChanged?.Invoke(false, null);
        }
    }

    public bool Send(string message, string lineEnding)
    {
        SerialPort? port;
        lock (_syncLock)
        {
            port = _serialPort;
            if (port is not { IsOpen: true })
            {
                ErrorOccurred?.Invoke("시리얼 포트가 연결되어 있지 않습니다.");
                return false;
            }
        }

        try
        {
            port.Write(message + lineEnding);
            return true;
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"시리얼 송신 오류: {ex.Message}");
            Disconnect();
            return false;
        }
    }

    private void OnSerialDataReceived(object sender, SerialDataReceivedEventArgs e)
    {
        SerialPort? port;
        lock (_syncLock)
        {
            port = _serialPort;
            if (port is not { IsOpen: true }) return;
        }

        try
        {
            int bytesToRead = port.BytesToRead;
            if (bytesToRead <= 0) return;

            byte[] buffer = new byte[bytesToRead];
            int bytesRead = port.Read(buffer, 0, bytesToRead);
            if (bytesRead <= 0) return;

            byte[] rawBytes = bytesRead == buffer.Length ? buffer : buffer[..bytesRead];
            RawBytesReceived?.Invoke(rawBytes);

            string chunk = Encoding.UTF8.GetString(rawBytes);
            if (string.IsNullOrEmpty(chunk)) return;

            List<string> linesToEmit = [];
            lock (_syncLock)
            {
                _flushTimer.Stop();
                _rxBuffer.Append(chunk);

                string accumulated = _rxBuffer.ToString();
                int lastNewline = accumulated.LastIndexOf('\n');
                if (lastNewline >= 0)
                {
                    string completePart = accumulated[..(lastNewline + 1)];
                    string remainder = accumulated[(lastNewline + 1)..];

                    _rxBuffer.Clear();
                    _rxBuffer.Append(remainder);

                    foreach (string rawLine in completePart.Split('\n'))
                    {
                        string cleaned = rawLine.TrimEnd('\r');
                        if (cleaned.Length > 0)
                        {
                            linesToEmit.Add(cleaned);
                        }
                    }
                }

                if (_rxBuffer.Length > 0)
                {
                    _flushTimer.Start();
                }
            }

            foreach (string line in linesToEmit)
            {
                DataReceived?.Invoke(line);
            }
        }
        catch (Exception ex)
        {
            ErrorOccurred?.Invoke($"시리얼 수신 오류: {ex.Message}");
            Disconnect();
        }
    }

    private void FlushRemainingBuffer()
    {
        string? remaining = null;
        lock (_syncLock)
        {
            if (_rxBuffer.Length > 0)
            {
                remaining = _rxBuffer.ToString().TrimEnd('\r', '\n');
                _rxBuffer.Clear();
            }
        }

        if (!string.IsNullOrEmpty(remaining))
        {
            DataReceived?.Invoke(remaining);
        }
    }

    private void OnSerialErrorReceived(object sender, SerialErrorReceivedEventArgs e)
    {
        ErrorOccurred?.Invoke($"시리얼 포트 하드웨어/프레임 오류: {e.EventType}");
    }

    private void ClosePortInternal(bool notify)
    {
        _flushTimer.Stop();
        _rxBuffer.Clear();

        if (_serialPort is null) return;

        try
        {
            _serialPort.DataReceived -= OnSerialDataReceived;
            _serialPort.ErrorReceived -= OnSerialErrorReceived;
            if (_serialPort.IsOpen)
            {
                _serialPort.Close();
            }
            _serialPort.Dispose();
        }
        catch
        {
            // Ignore cleanup errors when device is already unplugged
        }
        finally
        {
            _serialPort = null;
        }

        if (notify)
        {
            ConnectionChanged?.Invoke(false, null);
        }
    }

    public void Dispose()
    {
        lock (_syncLock)
        {
            if (_disposed) return;
            _disposed = true;
            ClosePortInternal(notify: false);
        }
        _flushTimer.Dispose();
    }
}
