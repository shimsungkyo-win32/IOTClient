using System.Text.Json;
using MQTTnet.Protocol;

namespace IoTClient;

public partial class Form1 : Form
{
    private readonly RestService _restService = new();
    private readonly WebSocketService _wsService = new();
    private readonly SerialService _serialService = new();
    private readonly MqttService _mqttService = new();
    private readonly MqttBrokerService _brokerService = new();
    private readonly MqttService _iotService = new();
    private readonly CoapService _coapService = new();
    private readonly CoapServerService _coapServerService = new();
    private readonly List<string> _serialLogEntries = [];
    private AppSettings _settings = new();
    private string _iotPumpState = "OFF";
    private double _iotTargetTemp;

    public Form1()
    {
        InitializeComponent();
        var version = Application.ProductVersion.Split('+')[0];
        if (!string.IsNullOrWhiteSpace(version))
        {
            Text = $"IoT Client v{version}";
        }
        try
        {
            if (Environment.ProcessPath is { Length: > 0 } exePath)
            {
                Icon = Icon.ExtractAssociatedIcon(exePath);
            }
        }
        catch
        {
            // Keep default form icon if extraction fails
        }
        WireServiceEvents();
        LoadInitialSettings();
        RefreshSerialPorts();
    }

    private void TabControlMain_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not TabControl tc || e.Index < 0 || e.Index >= tc.TabPages.Count) return;

        var tabPage = tc.TabPages[e.Index];
        bool isSelected = e.Index == tc.SelectedIndex;
        Rectangle bounds = e.Bounds;

        Color accent = tabPage == tabRest ? Color.FromArgb(22, 163, 74)          // Green
            : tabPage == tabSerial ? Color.FromArgb(15, 118, 110)                 // Teal
            : tabPage == tabMqtt ? Color.FromArgb(29, 78, 216)                    // Blue
            : tabPage == tabBroker ? Color.FromArgb(67, 56, 202)                  // Indigo
            : tabPage == tabIot ? Color.FromArgb(180, 83, 9)                      // Amber
            : tabPage == tabCoap ? Color.FromArgb(126, 34, 206)                   // Purple
            : Color.FromArgb(190, 18, 60);                                        // Rose (CoAP Server)

        Color bgColor = isSelected ? Color.White : Color.FromArgb(229, 231, 235);
        Color fgColor = isSelected ? Color.FromArgb(17, 24, 39) : Color.FromArgb(71, 85, 105);
        Color borderColor = Color.FromArgb(190, 198, 210);

        using (var bgBrush = new SolidBrush(bgColor))
        {
            e.Graphics.FillRectangle(bgBrush, bounds);
        }

        // Top colored accent bar (thicker & vivid on active tab)
        int barHeight = isSelected ? 4 : 2;
        Color barColor = isSelected ? accent : Color.FromArgb(140, accent);
        using (var barBrush = new SolidBrush(barColor))
        {
            e.Graphics.FillRectangle(barBrush, bounds.X, bounds.Y, bounds.Width, barHeight);
        }

        // Crisp border to clearly separate each tab
        using (var borderPen = new Pen(borderColor))
        {
            e.Graphics.DrawLine(borderPen, bounds.Left, bounds.Top, bounds.Left, bounds.Bottom);
            e.Graphics.DrawLine(borderPen, bounds.Right - 1, bounds.Top, bounds.Right - 1, bounds.Bottom);
            if (!isSelected)
            {
                e.Graphics.DrawLine(borderPen, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);
            }
        }

        using var font = new Font(tc.Font, isSelected ? FontStyle.Bold : FontStyle.Regular);
        Rectangle textRect = new(bounds.X, bounds.Y + barHeight, bounds.Width, bounds.Height - barHeight);
        TextRenderer.DrawText(
            e.Graphics,
            tabPage.Text,
            font,
            textRect,
            fgColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
    }

    private void WireServiceEvents()
    {
        _wsService.ConnectionStateChanged += (connected, status) =>
            InvokeIfRequired(() =>
            {
                btnWsConnect.Enabled = !connected;
                btnWsDisconnect.Enabled = connected;
                lblWsStatus.Text = status;
                lblWsStatus.ForeColor = connected ? Color.DarkGreen : Color.DarkRed;
            });

        _wsService.LogMessage += (tag, message) =>
            InvokeIfRequired(() => AppendWsLog(tag, message));

        _serialService.DataReceived += line =>
            InvokeIfRequired(() =>
            {
                if (!chkSerialHex.Checked)
                {
                    AppendSerialLog("RX", line);
                }
            });

        _serialService.RawBytesReceived += bytes =>
            InvokeIfRequired(() =>
            {
                if (chkSerialHex.Checked)
                {
                    AppendSerialLog("RX HEX", FormatHex(bytes));
                }
            });

        _serialService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendSerialLog("ERR", err));

        _serialService.ConnectionChanged += (connected, portName) =>
            InvokeIfRequired(() => UpdateSerialUiState(connected, portName));

        _mqttService.MessageReceived += (topic, qos, payload, retain) =>
            InvokeIfRequired(() =>
            {
                string formatted = FormatPayload(payload, chkPrettyJson.Checked);
                string retainTag = retain ? " [Retain]" : string.Empty;
                AppendMqttLog("RX", $"[{topic}] (QoS {(int)qos}){retainTag} {formatted}");
            });

        _mqttService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendMqttLog("ERR", err));

        _mqttService.ConnectionChanged += (connected, statusText) =>
            InvokeIfRequired(() => UpdateMqttUiState(connected, statusText));

        _brokerService.ClientConnected += clientInfo =>
            InvokeIfRequired(() =>
            {
                if (!lstBrokerClients.Items.Contains(clientInfo))
                {
                    lstBrokerClients.Items.Add(clientInfo);
                }
                AppendBrokerLog("SYS", $"클라이언트 접속: {clientInfo}");
            });

        _brokerService.ClientDisconnected += clientInfo =>
            InvokeIfRequired(() =>
            {
                string clientId = clientInfo.Split(' ')[0];
                for (int i = lstBrokerClients.Items.Count - 1; i >= 0; i--)
                {
                    if (lstBrokerClients.Items[i]?.ToString()?.StartsWith(clientId + " ") == true)
                    {
                        lstBrokerClients.Items.RemoveAt(i);
                    }
                }
                AppendBrokerLog("SYS", $"클라이언트 해제: {clientInfo}");
            });

        _brokerService.MessagePublished += (clientId, topic, qos, payload, retain) =>
            InvokeIfRequired(() =>
            {
                string formatted = FormatPayload(payload, chkBrokerPrettyJson.Checked);
                string retainTag = retain ? " [Retain]" : string.Empty;
                AppendBrokerLog("MSG", $"[{clientId}] -> [{topic}] (QoS {(int)qos}){retainTag} {formatted}");
            });

        _brokerService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendBrokerLog("ERR", err));

        _brokerService.ServerStateChanged += (running, statusText) =>
            InvokeIfRequired(() => UpdateBrokerUiState(running, statusText));

        _iotService.MessageReceived += (topic, _, payload, _) =>
            InvokeIfRequired(() => _ = HandleIotCommandAsync(topic, payload));

        _iotService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendIotLog("ERR", err));

        _iotService.ConnectionChanged += (connected, statusText) =>
            InvokeIfRequired(() => UpdateIotUiState(connected, statusText));

        _coapService.NotificationReceived += (key, packet) =>
            InvokeIfRequired(() =>
            {
                string seq = packet.ObserveSequence.HasValue ? $" seq={packet.ObserveSequence.Value}" : string.Empty;
                string cf = packet.ContentFormat.HasValue ? $" [{CoapService.GetContentFormatName(packet.ContentFormat)}]" : string.Empty;
                string formatted = FormatPayload(packet.PayloadText, chkCoapPrettyJson.Checked);
                AppendCoapLog("OBS", $"[{key}] {packet.CodeDescription}{seq}{cf} {formatted}");
            });

        _coapService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendCoapLog("ERR", err));

        _coapServerService.ServerStateChanged += (running, statusText) =>
            InvokeIfRequired(() => UpdateCoapServerUiState(running, statusText));

        _coapServerService.RequestReceived += (tag, msg) =>
            InvokeIfRequired(() => AppendCoapSrvLog(tag, msg));

        _coapServerService.ResourcesChanged += _ =>
            InvokeIfRequired(RefreshCoapServerResources);

        _coapServerService.ErrorOccurred += err =>
            InvokeIfRequired(() => AppendCoapSrvLog("ERR", err));
    }

    private void LoadInitialSettings()
    {
        _settings = AppSettings.Load();

        cboBaudRate.SelectedItem = _settings.BaudRate.ToString();
        if (cboBaudRate.SelectedIndex < 0) cboBaudRate.SelectedItem = "115200";

        cboLineEnding.SelectedItem = _settings.LineEnding;
        if (cboLineEnding.SelectedIndex < 0) cboLineEnding.SelectedItem = @"\n";

        txtMqttHost.Text = _settings.MqttHost;
        txtMqttPort.Text = _settings.MqttPort;
        txtMqttClientId.Text = $"cs_test_{Random.Shared.Next(1000, 10000)}";
        txtMqttUser.Text = _settings.MqttUsername;
        cboMqttTransport.SelectedItem = _settings.MqttTransport;
        if (cboMqttTransport.SelectedIndex < 0) cboMqttTransport.SelectedItem = "TCP";
        txtMqttWsPath.Text = _settings.MqttWsPath;
        chkMqttTls.Checked = _settings.MqttUseTls;
        chkMqttIgnoreCert.Checked = _settings.MqttIgnoreCert;
        txtMqttCaCert.Text = _settings.MqttCaCertPath;
        txtMqttClientCert.Text = _settings.MqttClientCertPath;
        UpdateMqttTransportControls();
        txtSubTopic.Text = _settings.LastSubTopic;
        txtPubTopic.Text = _settings.LastPubTopic;
        chkPrettyJson.Checked = _settings.PrettyJson;

        cboSubQos.SelectedIndex = 0;
        cboPubQos.SelectedIndex = 0;

        txtBrokerPort.Text = _settings.BrokerPort;
        txtBrokerUser.Text = _settings.BrokerUsername;
        txtBrokerPubTopic.Text = _settings.LastBrokerPubTopic;
        chkBrokerPrettyJson.Checked = _settings.PrettyJson;
        cboBrokerPubQos.SelectedIndex = 0;

        string ipList = string.Join(", ", MqttBrokerService.GetLocalIpAddresses());
        lblBrokerIp.Text = $"내 PC IP: {ipList}  (외부 기기/같은 PC 다른 탭에서 이 IP로 접속)";

        txtIotHost.Text = _settings.IotHost;
        txtIotPort.Text = _settings.IotPort;
        txtIotClientId.Text = _settings.IotClientId;
        txtIotUser.Text = _settings.IotUsername;
        txtIotCmdTopic.Text = _settings.IotCmdTopic;
        cboIotCmdQos.SelectedItem = _settings.IotCmdQos;
        if (cboIotCmdQos.SelectedIndex < 0) cboIotCmdQos.SelectedItem = "1";
        txtIotStatusTopic.Text = _settings.IotStatusTopic;
        cboIotStatusQos.SelectedItem = _settings.IotStatusQos;
        if (cboIotStatusQos.SelectedIndex < 0) cboIotStatusQos.SelectedItem = "0";
        chkIotAutoAck.Checked = _settings.IotAutoAck;

        txtCoapHost.Text = _settings.CoapHost;
        txtCoapPort.Text = _settings.CoapPort;
        txtCoapPath.Text = _settings.CoapPath;
        cboCoapMethod.SelectedItem = _settings.CoapMethod;
        if (cboCoapMethod.SelectedIndex < 0) cboCoapMethod.SelectedItem = "GET";
        cboCoapType.SelectedItem = _settings.CoapMsgType;
        if (cboCoapType.SelectedIndex < 0) cboCoapType.SelectedItem = "CON";
        cboCoapFormat.SelectedItem = _settings.CoapContentFormat;
        if (cboCoapFormat.SelectedIndex < 0) cboCoapFormat.SelectedIndex = 0;
        txtCoapTimeout.Text = _settings.CoapTimeoutMs;
        txtCoapObservePath.Text = _settings.CoapObservePath;
        chkCoapPrettyJson.Checked = _settings.CoapPrettyJson;
        cboCoapPreset.SelectedIndex = 0;

        cboRestMethod.SelectedItem = _settings.RestMethod;
        if (cboRestMethod.SelectedIndex < 0) cboRestMethod.SelectedItem = "GET";
        txtRestUrl.Text = _settings.RestUrl;
        txtRestParams.Text = _settings.RestParams;
        cboRestAuthType.SelectedItem = _settings.RestAuthType switch
        {
            "bearer" => "Bearer Token",
            "basic" => "Basic Auth",
            "apikey" => "API Key (Header)",
            _ => "No Auth"
        };
        if (cboRestAuthType.SelectedIndex < 0) cboRestAuthType.SelectedIndex = 0;
        txtRestAuth1.Text = _settings.RestAuthType switch
        {
            "bearer" => _settings.RestBearerToken,
            "basic" => _settings.RestBasicUser,
            "apikey" => _settings.RestApiKeyName,
            _ => string.Empty
        };
        cboRestBodyType.SelectedItem = _settings.RestBodyType;
        if (cboRestBodyType.SelectedIndex < 0) cboRestBodyType.SelectedItem = "json";
        cboRestRespView.SelectedIndex = 0;
        txtRestTimeout.Text = _settings.RestTimeoutMs;
        txtRestHeaders.Text = _settings.RestHeaders;
        txtRestBody.Text = _settings.RestBody;
        chkRestIgnoreSsl.Checked = _settings.RestIgnoreSsl;
        txtWsUrl.Text = _settings.WsUrl;
        txtWsMessage.Text = _settings.WsMessage;
        cboRestEnv.SelectedItem = _settings.ApiActiveEnv;
        if (cboRestEnv.SelectedIndex < 0) cboRestEnv.SelectedItem = "Staging";
        UpdateRestAuthFields();
        RenderRestEnvVars();
        UpdateRestResolvedUrl();
        RenderRestCollections();
        RenderRestHistory();

        txtCoapSrvPort.Text = _settings.CoapServerPort;
        txtCoapSrvPath.Text = _settings.CoapServerNotifyPath;
        txtCoapSrvPayload.Text = "{\"temp\": 25.0, \"unit\": \"C\"}";
        chkCoapSrvPrettyJson.Checked = _settings.CoapServerPrettyJson;
        string coapIpList = string.Join(", ", MqttBrokerService.GetLocalIpAddresses());
        lblCoapSrvIp.Text = $"내 PC IP: {coapIpList}  (외부 기기/CoAP 통신 탭에서 localhost 또는 이 IP로 접속)";
        RefreshCoapServerResources();
    }

    private void SaveCurrentSettings()
    {
        _settings.LastComPort = cboComPort.SelectedItem?.ToString();
        if (int.TryParse(cboBaudRate.SelectedItem?.ToString(), out int baud))
        {
            _settings.BaudRate = baud;
        }
        _settings.LineEnding = cboLineEnding.SelectedItem?.ToString() ?? @"\n";

        _settings.MqttHost = txtMqttHost.Text.Trim();
        _settings.MqttPort = txtMqttPort.Text.Trim();
        _settings.MqttUsername = txtMqttUser.Text.Trim();
        _settings.MqttTransport = cboMqttTransport.SelectedItem?.ToString() ?? "TCP";
        _settings.MqttWsPath = txtMqttWsPath.Text.Trim();
        _settings.MqttUseTls = chkMqttTls.Checked;
        _settings.MqttIgnoreCert = chkMqttIgnoreCert.Checked;
        _settings.MqttCaCertPath = txtMqttCaCert.Text.Trim();
        _settings.MqttClientCertPath = txtMqttClientCert.Text.Trim();
        _settings.LastSubTopic = txtSubTopic.Text.Trim();
        _settings.LastPubTopic = txtPubTopic.Text.Trim();
        _settings.PrettyJson = chkPrettyJson.Checked;

        _settings.BrokerPort = txtBrokerPort.Text.Trim();
        _settings.BrokerUsername = txtBrokerUser.Text.Trim();
        _settings.LastBrokerPubTopic = txtBrokerPubTopic.Text.Trim();

        _settings.IotHost = txtIotHost.Text.Trim();
        _settings.IotPort = txtIotPort.Text.Trim();
        _settings.IotClientId = txtIotClientId.Text.Trim();
        _settings.IotUsername = txtIotUser.Text.Trim();
        _settings.IotCmdTopic = txtIotCmdTopic.Text.Trim();
        _settings.IotCmdQos = cboIotCmdQos.SelectedItem?.ToString() ?? "1";
        _settings.IotStatusTopic = txtIotStatusTopic.Text.Trim();
        _settings.IotStatusQos = cboIotStatusQos.SelectedItem?.ToString() ?? "0";
        _settings.IotAutoAck = chkIotAutoAck.Checked;

        _settings.CoapHost = txtCoapHost.Text.Trim();
        _settings.CoapPort = txtCoapPort.Text.Trim();
        _settings.CoapPath = txtCoapPath.Text.Trim();
        _settings.CoapMethod = cboCoapMethod.SelectedItem?.ToString() ?? "GET";
        _settings.CoapMsgType = cboCoapType.SelectedItem?.ToString() ?? "CON";
        _settings.CoapContentFormat = cboCoapFormat.SelectedItem?.ToString() ?? "application/json (50)";
        _settings.CoapTimeoutMs = txtCoapTimeout.Text.Trim();
        _settings.CoapObservePath = txtCoapObservePath.Text.Trim();
        _settings.CoapPrettyJson = chkCoapPrettyJson.Checked;

        _settings.RestMethod = cboRestMethod.SelectedItem?.ToString() ?? "GET";
        _settings.RestUrl = txtRestUrl.Text.Trim();
        _settings.RestParams = txtRestParams.Text;
        _settings.RestAuthType = GetSelectedAuthTypeKey();
        if (_settings.RestAuthType == "bearer") _settings.RestBearerToken = txtRestAuth1.Text.Trim();
        else if (_settings.RestAuthType == "basic") _settings.RestBasicUser = txtRestAuth1.Text.Trim();
        else if (_settings.RestAuthType == "apikey") _settings.RestApiKeyName = txtRestAuth1.Text.Trim();
        _settings.RestBodyType = cboRestBodyType.SelectedItem?.ToString() ?? "none";
        _settings.RestTimeoutMs = txtRestTimeout.Text.Trim();
        _settings.RestHeaders = txtRestHeaders.Text;
        _settings.RestBody = txtRestBody.Text;
        _settings.RestIgnoreSsl = chkRestIgnoreSsl.Checked;
        _settings.WsUrl = txtWsUrl.Text.Trim();
        _settings.WsMessage = txtWsMessage.Text;
        _settings.ApiActiveEnv = cboRestEnv.SelectedItem?.ToString() ?? "Staging";

        _settings.CoapServerPort = txtCoapSrvPort.Text.Trim();
        _settings.CoapServerNotifyPath = txtCoapSrvPath.Text.Trim();
        _settings.CoapServerPrettyJson = chkCoapSrvPrettyJson.Checked;

        _settings.Save();
    }

    // =========================================================================
    // Serial Tab Handlers
    // =========================================================================

    private void RefreshSerialPorts()
    {
        string? previous = cboComPort.SelectedItem?.ToString() ?? _settings.LastComPort;
        string[] ports = SerialService.GetAvailablePorts();

        cboComPort.Items.Clear();
        cboComPort.Items.AddRange(ports);

        if (ports.Length > 0)
        {
            int idx = previous is not null ? Array.IndexOf(ports, previous) : -1;
            cboComPort.SelectedIndex = idx >= 0 ? idx : 0;
        }
    }

    private void BtnRefreshPorts_Click(object? sender, EventArgs e)
    {
        RefreshSerialPorts();
        AppendSerialLog("SYS", $"COM 포트 목록 새로고침 완료 ({cboComPort.Items.Count}개 발견)");
    }

    private void BtnSerialConnect_Click(object? sender, EventArgs e)
    {
        if (_serialService.IsConnected)
        {
            _serialService.Disconnect();
            AppendSerialLog("SYS", "시리얼 연결이 해제되었습니다.");
            return;
        }

        string? port = cboComPort.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(port))
        {
            AppendSerialLog("ERR", "선택된 COM 포트가 없습니다.");
            return;
        }

        if (!int.TryParse(cboBaudRate.SelectedItem?.ToString(), out int baudRate))
        {
            baudRate = 115200;
        }

        _serialService.Connect(port, baudRate);
        if (_serialService.IsConnected)
        {
            AppendSerialLog("SYS", $"{port} ({baudRate} bps) 연결됨");
        }
    }

    private void BtnSerialSend_Click(object? sender, EventArgs e)
    {
        SendSerialMessage();
    }

    private void TxtSerialSend_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            SendSerialMessage();
        }
    }

    private void SendSerialMessage()
    {
        string text = txtSerialSend.Text;
        if (string.IsNullOrEmpty(text)) return;

        string lineEnding = cboLineEnding.SelectedItem?.ToString() switch
        {
            @"\n" => "\n",
            @"\r\n" => "\r\n",
            _ => string.Empty
        };

        if (_serialService.Send(text, lineEnding))
        {
            if (chkSerialHex.Checked)
            {
                byte[] sentBytes = System.Text.Encoding.UTF8.GetBytes(text + lineEnding);
                AppendSerialLog("TX HEX", FormatHex(sentBytes));
            }
            else
            {
                AppendSerialLog("TX", text);
            }
            txtSerialSend.Clear();
        }
    }

    private void BtnSerialClear_Click(object? sender, EventArgs e)
    {
        _serialLogEntries.Clear();
        txtSerialLog.Clear();
    }

    private void BtnSerialSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtSerialLog.Text))
        {
            AppendSerialLog("SYS", "저장할 로그가 없습니다.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*",
            FileName = $"serial_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dialog.FileName, txtSerialLog.Text);
                AppendSerialLog("SYS", $"로그 저장 완료: {dialog.FileName}");
            }
            catch (Exception ex)
            {
                AppendSerialLog("ERR", $"로그 저장 실패: {ex.Message}");
            }
        }
    }

    private void UpdateSerialUiState(bool connected, string? portName)
    {
        btnSerialConnect.Text = connected ? "연결 해제" : "연결";
        lblSerialStatus.Text = connected ? $"Connected ({portName})" : "Disconnected";
        lblSerialStatus.ForeColor = connected ? Color.DarkGreen : Color.DarkRed;

        cboComPort.Enabled = !connected;
        btnRefreshPorts.Enabled = !connected;
        cboBaudRate.Enabled = !connected;
    }

    private void AppendSerialLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        string safeMessage = SanitizeControlChars(message);
        string entry = $"[{timestamp}] [{tag}] {safeMessage}";
        _serialLogEntries.Add(entry);

        if (MatchesSerialFilter(entry))
        {
            txtSerialLog.AppendText(entry + Environment.NewLine);
        }
    }

    private void SerialLogFilter_Changed(object? sender, EventArgs e)
    {
        RebuildSerialLogView();
    }

    private void RebuildSerialLogView()
    {
        var filtered = _serialLogEntries.Where(MatchesSerialFilter);
        txtSerialLog.Text = string.Join(Environment.NewLine, filtered);
        if (txtSerialLog.TextLength > 0)
        {
            txtSerialLog.AppendText(Environment.NewLine);
        }
        txtSerialLog.SelectionStart = txtSerialLog.TextLength;
        txtSerialLog.ScrollToCaret();
    }

    private bool MatchesSerialFilter(string entry)
    {
        string selected = cboSerialFilter.SelectedItem?.ToString() ?? "전체";
        bool matchLevel = selected switch
        {
            "전체" => true,
            "TX만" => entry.Contains("] [TX", StringComparison.Ordinal),
            "RX만" => entry.Contains("] [RX", StringComparison.Ordinal),
            _ => entry.Contains(selected, StringComparison.OrdinalIgnoreCase)
        };

        if (!matchLevel) return false;

        string keyword = txtSerialSearch.Text.Trim();
        return string.IsNullOrEmpty(keyword) ||
               entry.Contains(keyword, StringComparison.OrdinalIgnoreCase);
    }

    private static string SanitizeControlChars(string text)
    {
        if (string.IsNullOrEmpty(text)) return string.Empty;

        System.Text.StringBuilder? sb = null;
        for (int i = 0; i < text.Length; i++)
        {
            char c = text[i];
            if (c < 0x20 && c != '\t' && c != '\r' && c != '\n')
            {
                sb ??= new System.Text.StringBuilder(text.Length + 8).Append(text, 0, i);
                sb.Append($"<{(int)c:X2}>");
            }
            else if (sb is not null)
            {
                sb.Append(c);
            }
        }

        return sb?.ToString() ?? text;
    }

    private static string FormatHex(byte[] bytes)
    {
        return string.Join(" ", bytes.Select(b => b.ToString("X2")));
    }

    // =========================================================================
    // MQTT Tab Handlers
    // =========================================================================

    private async void BtnMqttConnect_Click(object? sender, EventArgs e)
    {
        btnMqttConnect.Enabled = false;
        try
        {
            if (_mqttService.IsConnected)
            {
                await _mqttService.DisconnectAsync();
                AppendMqttLog("SYS", "MQTT 브로커 연결 해제됨");
                return;
            }

            if (!int.TryParse(txtMqttPort.Text.Trim(), out int port) || port is < 1 or > 65535)
            {
                AppendMqttLog("ERR", "유효한 포트 번호(1~65535)를 입력해 주세요.");
                return;
            }

            string host = txtMqttHost.Text.Trim();
            string clientId = txtMqttClientId.Text.Trim();
            string username = txtMqttUser.Text.Trim();
            string password = txtMqttPass.Text;
            bool useWebSocket = cboMqttTransport.SelectedItem?.ToString() == "WebSocket";
            bool useTls = chkMqttTls.Checked;
            bool ignoreCert = chkMqttIgnoreCert.Checked;
            string wsPath = txtMqttWsPath.Text.Trim();
            string caCertPath = txtMqttCaCert.Text.Trim();
            string clientCertPath = txtMqttClientCert.Text.Trim();

            string proto = useWebSocket ? (useTls ? "wss" : "ws") : (useTls ? "mqtts" : "mqtt");
            AppendMqttLog("SYS", $"연결 시도 중... ({proto}://{host}:{port})");
            bool ok = await _mqttService.ConnectAsync(
                host, port, clientId, username, password,
                useWebSocket, useTls, ignoreCert, wsPath, caCertPath, clientCertPath);
            if (ok)
            {
                AppendMqttLog("SYS", $"MQTT 브로커 연결 성공 ({proto}://{host}:{port})");
            }
        }
        finally
        {
            btnMqttConnect.Enabled = true;
        }
    }

    private async void BtnSubscribe_Click(object? sender, EventArgs e)
    {
        string topic = txtSubTopic.Text.Trim();
        var qos = ParseQos(cboSubQos);

        if (await _mqttService.SubscribeAsync(topic, qos))
        {
            if (!lstSubscribedTopics.Items.Contains(topic))
            {
                lstSubscribedTopics.Items.Add(topic);
            }
            AppendMqttLog("SYS", $"구독 완료: {topic} (QoS {(int)qos})");
        }
    }

    private async void BtnUnsubscribe_Click(object? sender, EventArgs e)
    {
        string? topic = lstSubscribedTopics.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(topic))
        {
            topic = txtSubTopic.Text.Trim();
        }

        if (string.IsNullOrWhiteSpace(topic))
        {
            AppendMqttLog("ERR", "구독 해제할 토픽을 선택하거나 입력해 주세요.");
            return;
        }

        if (await _mqttService.UnsubscribeAsync(topic))
        {
            lstSubscribedTopics.Items.Remove(topic);
            AppendMqttLog("SYS", $"구독 해제 완료: {topic}");
        }
    }

    private async void BtnPublish_Click(object? sender, EventArgs e)
    {
        string topic = txtPubTopic.Text.Trim();
        string payload = txtPubPayload.Text;
        var qos = ParseQos(cboPubQos);
        bool retain = chkRetain.Checked;

        if (await _mqttService.PublishAsync(topic, payload, qos, retain))
        {
            string formatted = FormatPayload(payload, chkPrettyJson.Checked);
            AppendMqttLog("TX", $"[{topic}] (QoS {(int)qos}) {formatted}");
        }
    }

    private void BtnMqttClear_Click(object? sender, EventArgs e)
    {
        txtMqttLog.Clear();
    }

    private void UpdateMqttUiState(bool connected, string statusText)
    {
        btnMqttConnect.Text = connected ? "연결 해제" : "연결";
        lblMqttStatus.Text = statusText;
        lblMqttStatus.ForeColor = connected ? Color.DarkGreen : Color.DarkRed;

        txtMqttHost.Enabled = !connected;
        txtMqttPort.Enabled = !connected;
        txtMqttClientId.Enabled = !connected;
        txtMqttUser.Enabled = !connected;
        txtMqttPass.Enabled = !connected;
        cboMqttTransport.Enabled = !connected;
        chkMqttTls.Enabled = !connected;

        if (!connected)
        {
            UpdateMqttTransportControls();
            lstSubscribedTopics.Items.Clear();
        }
        else
        {
            txtMqttWsPath.Enabled = false;
            chkMqttIgnoreCert.Enabled = false;
            btnBrowseCaCert.Enabled = false;
            btnBrowseClientCert.Enabled = false;
            btnClearCerts.Enabled = false;
        }
    }

    private void BtnBrowseCaCert_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "CA 인증서 선택",
            Filter = "Certificate Files (*.crt;*.pem;*.cer)|*.crt;*.pem;*.cer|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtMqttCaCert.Text = dialog.FileName;
        }
    }

    private void BtnBrowseClientCert_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Client 인증서 선택 (.pfx / .p12)",
            Filter = "PKCS#12 Files (*.pfx;*.p12)|*.pfx;*.p12|All Files (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            txtMqttClientCert.Text = dialog.FileName;
        }
    }

    private void BtnClearCerts_Click(object? sender, EventArgs e)
    {
        txtMqttCaCert.Clear();
        txtMqttClientCert.Clear();
    }

    private void MqttTransportOrTls_Changed(object? sender, EventArgs e)
    {
        UpdateMqttTransportControls();

        string currentPort = txtMqttPort.Text.Trim();
        if (currentPort is "1883" or "8883" or "8083" or "8084")
        {
            bool useWs = cboMqttTransport.SelectedItem?.ToString() == "WebSocket";
            bool useTls = chkMqttTls.Checked;
            txtMqttPort.Text = useWs
                ? (useTls ? "8084" : "8083")
                : (useTls ? "8883" : "1883");
        }
    }

    private void UpdateMqttTransportControls()
    {
        bool useWs = cboMqttTransport.SelectedItem?.ToString() == "WebSocket";
        bool useTls = chkMqttTls.Checked;
        txtMqttWsPath.Enabled = useWs;
        chkMqttIgnoreCert.Enabled = useTls;
        btnBrowseCaCert.Enabled = useTls;
        btnBrowseClientCert.Enabled = useTls;
        btnClearCerts.Enabled = useTls;
    }

    private void AppendMqttLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtMqttLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    private static MqttQualityOfServiceLevel ParseQos(ComboBox comboBox)
    {
        return comboBox.SelectedItem?.ToString() switch
        {
            "1" => MqttQualityOfServiceLevel.AtLeastOnce,
            "2" => MqttQualityOfServiceLevel.ExactlyOnce,
            _ => MqttQualityOfServiceLevel.AtMostOnce
        };
    }

    private static string FormatPayload(string payload, bool prettyJson)
    {
        if (!prettyJson || string.IsNullOrWhiteSpace(payload))
        {
            return payload;
        }

        string trimmed = payload.TrimStart();
        if (!trimmed.StartsWith('{') && !trimmed.StartsWith('['))
        {
            return payload;
        }

        try
        {
            using var doc = JsonDocument.Parse(payload);
            return Environment.NewLine + JsonSerializer.Serialize(
                doc.RootElement,
                new JsonSerializerOptions { WriteIndented = true });
        }
        catch
        {
            return payload;
        }
    }

    private void InvokeIfRequired(Action action)
    {
        if (IsDisposed || Disposing) return;

        if (InvokeRequired)
        {
            try
            {
                BeginInvoke(action);
            }
            catch (ObjectDisposedException)
            {
                // Ignore if form was disposed concurrently
            }
        }
        else
        {
            action();
        }
    }

    private void Form1_FormClosing(object? sender, FormClosingEventArgs e)
    {
        SaveCurrentSettings();
        _restService.Dispose();
        _wsService.Dispose();
        _serialService.Dispose();
        _mqttService.Dispose();
        _brokerService.Dispose();
        _iotService.Dispose();
        _coapService.Dispose();
        _coapServerService.Dispose();
    }

    // =========================================================================
    // Local MQTT Broker Tab Handlers
    // =========================================================================

    private async void BtnBrokerToggle_Click(object? sender, EventArgs e)
    {
        btnBrokerToggle.Enabled = false;
        try
        {
            if (_brokerService.IsRunning)
            {
                await _brokerService.StopAsync();
                AppendBrokerLog("SYS", "로컬 MQTT 브로커가 중지되었습니다.");
                return;
            }

            if (!int.TryParse(txtBrokerPort.Text.Trim(), out int port) || port is < 1 or > 65535)
            {
                AppendBrokerLog("ERR", "유효한 포트 번호(1~65535)를 입력해 주세요.");
                return;
            }

            string user = txtBrokerUser.Text.Trim();
            string pass = txtBrokerPass.Text;

            bool started = await _brokerService.StartAsync(port, user, pass);
            if (started)
            {
                string ipHint = MqttBrokerService.GetLocalIpHint();
                AppendBrokerLog("SYS", $"로컬 MQTT 브로커 시작됨 (아두이노 접속 주소: {ipHint}:{port})");
            }
        }
        finally
        {
            btnBrokerToggle.Enabled = true;
        }
    }

    private async void BtnBrokerPublish_Click(object? sender, EventArgs e)
    {
        string topic = txtBrokerPubTopic.Text.Trim();
        string payload = txtBrokerPubPayload.Text;
        var qos = ParseQos(cboBrokerPubQos);
        bool retain = chkBrokerRetain.Checked;

        await _brokerService.PublishFromServerAsync(topic, payload, qos, retain);
    }

    private void BtnBrokerClear_Click(object? sender, EventArgs e)
    {
        txtBrokerLog.Clear();
    }

    private void UpdateBrokerUiState(bool running, string statusText)
    {
        btnBrokerToggle.Text = running ? "서버 중지" : "서버 시작";
        lblBrokerStatus.Text = statusText;
        lblBrokerStatus.ForeColor = running ? Color.DarkGreen : Color.DarkRed;

        txtBrokerPort.Enabled = !running;
        txtBrokerUser.Enabled = !running;
        txtBrokerPass.Enabled = !running;

        if (!running)
        {
            lstBrokerClients.Items.Clear();
        }
    }

    private void AppendBrokerLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtBrokerLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    // =========================================================================
    // IOT Device Simulator Tab Handlers (based on docs/iot.py)
    // =========================================================================

    private async void BtnIotConnect_Click(object? sender, EventArgs e)
    {
        btnIotConnect.Enabled = false;
        try
        {
            if (_iotService.IsConnected)
            {
                await _iotService.DisconnectAsync();
                AppendIotLog("SYS", "가상 IOT 장비 연결 해제됨");
                return;
            }

            if (!int.TryParse(txtIotPort.Text.Trim(), out int port) || port is < 1 or > 65535)
            {
                AppendIotLog("ERR", "유효한 포트 번호(1~65535)를 입력해 주세요.");
                return;
            }

            string host = txtIotHost.Text.Trim();
            string clientId = txtIotClientId.Text.Trim();
            string username = txtIotUser.Text.Trim();
            string password = txtIotPass.Text;
            string cmdTopic = txtIotCmdTopic.Text.Trim();

            AppendIotLog("SYS", $"브로커 연결 시도 중... ({host}:{port}, ClientID={clientId})");
            bool ok = await _iotService.ConnectAsync(host, port, clientId, username, password);
            if (ok)
            {
                AppendIotLog("SYS", "MQTT 브로커 연결 성공");
                if (!string.IsNullOrWhiteSpace(cmdTopic))
                {
                    var cmdQos = ParseQos(cboIotCmdQos);
                    bool subOk = await _iotService.SubscribeAsync(cmdTopic, cmdQos);
                    if (subOk)
                    {
                        AppendIotLog("SYS", $"CMD 토픽 구독 완료 (QoS {(int)cmdQos}): {cmdTopic}");
                    }
                }
            }
        }
        finally
        {
            btnIotConnect.Enabled = true;
        }
    }

    private async Task HandleIotCommandAsync(string topic, string payload)
    {
        AppendIotLog("RX", $"수신 [{topic}]: {payload}");

        string pump = string.Empty;
        double targetTemp = 0;

        try
        {
            using var doc = JsonDocument.Parse(payload);
            var root = doc.RootElement;

            if (root.TryGetProperty("pump", out var pumpProp) && pumpProp.ValueKind == JsonValueKind.String)
            {
                pump = pumpProp.GetString() ?? string.Empty;
            }

            if (root.TryGetProperty("target_temp", out var tempProp) && tempProp.TryGetDouble(out double parsedTemp))
            {
                targetTemp = parsedTemp;
            }
        }
        catch (JsonException ex)
        {
            AppendIotLog("ERR", $"JSON 파싱 에러: {ex.Message}");
            return;
        }

        if (string.Equals(pump, "ON", StringComparison.OrdinalIgnoreCase))
        {
            _iotPumpState = "ON";
            UpdateIotPumpBadge();
            AppendIotLog("동작", "펌프 릴레이 ON");
        }
        else if (string.Equals(pump, "OFF", StringComparison.OrdinalIgnoreCase))
        {
            _iotPumpState = "OFF";
            UpdateIotPumpBadge();
            AppendIotLog("동작", "펌프 릴레이 OFF");
        }

        if (targetTemp > 0)
        {
            _iotTargetTemp = targetTemp;
            lblIotTempValue.Text = $"{_iotTargetTemp} °C";
            AppendIotLog("설정", $"목표 온도를 {_iotTargetTemp}도로 변경");
        }

        if (chkIotAutoAck.Checked)
        {
            await PublishIotStatusAsync(string.IsNullOrEmpty(pump) ? _iotPumpState : pump);
        }
    }

    private async void BtnIotTogglePump_Click(object? sender, EventArgs e)
    {
        _iotPumpState = _iotPumpState == "ON" ? "OFF" : "ON";
        UpdateIotPumpBadge();
        AppendIotLog("수동", $"펌프 릴레이 {_iotPumpState}");

        if (_iotService.IsConnected && chkIotAutoAck.Checked)
        {
            await PublishIotStatusAsync(_iotPumpState);
        }
    }

    private async void BtnIotSendStatus_Click(object? sender, EventArgs e)
    {
        await PublishIotStatusAsync(_iotPumpState);
    }

    private async Task PublishIotStatusAsync(string pumpValue)
    {
        string statusTopic = txtIotStatusTopic.Text.Trim();
        if (string.IsNullOrWhiteSpace(statusTopic))
        {
            AppendIotLog("ERR", "응답(Status) 토픽이 비어 있습니다.");
            return;
        }

        var statusQos = ParseQos(cboIotStatusQos);
        string ack = JsonSerializer.Serialize(new { pump = pumpValue, result = "OK" });
        if (await _iotService.PublishAsync(statusTopic, ack, statusQos, false))
        {
            AppendIotLog("TX ACK", $"[{statusTopic}] (QoS {(int)statusQos}) {ack}");
        }
    }

    private void BtnIotClear_Click(object? sender, EventArgs e)
    {
        txtIotLog.Clear();
    }

    private void UpdateIotPumpBadge()
    {
        bool isOn = _iotPumpState == "ON";
        lblIotPumpValue.Text = _iotPumpState;
        lblIotPumpValue.BackColor = isOn ? Color.LightGreen : Color.Gainsboro;
        lblIotPumpValue.ForeColor = isOn ? Color.DarkGreen : Color.DimGray;
    }

    private void UpdateIotUiState(bool connected, string statusText)
    {
        btnIotConnect.Text = connected ? "연결 해제" : "연결";
        lblIotStatus.Text = statusText;
        lblIotStatus.ForeColor = connected ? Color.DarkGreen : Color.DarkRed;

        txtIotHost.Enabled = !connected;
        txtIotPort.Enabled = !connected;
        txtIotClientId.Enabled = !connected;
        txtIotUser.Enabled = !connected;
        txtIotPass.Enabled = !connected;
        txtIotCmdTopic.Enabled = !connected;
        cboIotCmdQos.Enabled = !connected;
    }

    private void AppendIotLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtIotLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    // =========================================================================
    // CoAP Tab Handlers (RFC 7252 / RFC 7641)
    // =========================================================================

    private void CboCoapPreset_SelectedIndexChanged(object? sender, EventArgs e)
    {
        switch (cboCoapPreset.SelectedItem?.ToString())
        {
            case "coap.me (5683)":
                txtCoapHost.Text = "coap.me";
                txtCoapPort.Text = "5683";
                txtCoapPath.Text = "/.well-known/core";
                txtCoapObservePath.Text = "/obs";
                cboCoapMethod.SelectedItem = "GET";
                break;
            case "californium.eclipseprojects.io (5683)":
                txtCoapHost.Text = "californium.eclipseprojects.io";
                txtCoapPort.Text = "5683";
                txtCoapPath.Text = "/.well-known/core";
                txtCoapObservePath.Text = "/obs";
                cboCoapMethod.SelectedItem = "GET";
                break;
            case "localhost (5683)":
                txtCoapHost.Text = "localhost";
                txtCoapPort.Text = "5683";
                txtCoapPath.Text = "/.well-known/core";
                txtCoapObservePath.Text = "/sensor/temp";
                cboCoapMethod.SelectedItem = "GET";
                break;
        }
    }

    private async void BtnCoapSend_Click(object? sender, EventArgs e)
    {
        await SendCoapRequestAsync();
    }

    private async void TxtCoapPath_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await SendCoapRequestAsync();
        }
    }

    private async Task SendCoapRequestAsync()
    {
        if (!TryGetCoapEndpoint(out string host, out int port, out int timeoutMs))
        {
            return;
        }

        string path = txtCoapPath.Text.Trim();
        var method = cboCoapMethod.SelectedItem?.ToString() switch
        {
            "POST" => CoapMethod.Post,
            "PUT" => CoapMethod.Put,
            "DELETE" => CoapMethod.Delete,
            _ => CoapMethod.Get
        };
        var msgType = cboCoapType.SelectedItem?.ToString() == "NON"
            ? CoapMessageType.NonConfirmable
            : CoapMessageType.Confirmable;
        int? contentFormat = ParseCoapContentFormat(cboCoapFormat.SelectedItem?.ToString());
        string payload = txtCoapPayload.Text;

        btnCoapSend.Enabled = false;
        lblCoapStatus.Text = "Sending...";
        lblCoapStatus.ForeColor = Color.DarkOrange;

        try
        {
            string bodyPreview = (method is CoapMethod.Post or CoapMethod.Put) && !string.IsNullOrEmpty(payload)
                ? $" {FormatPayload(payload, chkCoapPrettyJson.Checked)}"
                : string.Empty;
            AppendCoapLog("TX", $"{method} ({msgType}) coap://{host}:{port}{NormalizeCoapPath(path)}{bodyPreview}");

            var response = await _coapService.SendRequestAsync(
                host, port, method, msgType, path, payload, contentFormat, timeoutMs);

            if (response is not null)
            {
                string cf = response.ContentFormat.HasValue
                    ? $" [{CoapService.GetContentFormatName(response.ContentFormat)}]"
                    : string.Empty;
                string formatted = FormatPayload(response.PayloadText, chkCoapPrettyJson.Checked);
                AppendCoapLog("RX", $"{response.Type} {response.CodeDescription} (MID={response.MessageId}){cf} {formatted}");
                lblCoapStatus.Text = response.CodeDescription;
                lblCoapStatus.ForeColor = (response.Code >> 5) == 2 ? Color.DarkGreen : Color.DarkRed;
            }
            else
            {
                lblCoapStatus.Text = "Timeout / Error";
                lblCoapStatus.ForeColor = Color.DarkRed;
            }
        }
        finally
        {
            btnCoapSend.Enabled = true;
        }
    }

    private async void BtnCoapPing_Click(object? sender, EventArgs e)
    {
        if (!TryGetCoapEndpoint(out string host, out int port, out int timeoutMs))
        {
            return;
        }

        btnCoapPing.Enabled = false;
        lblCoapStatus.Text = "Pinging...";
        lblCoapStatus.ForeColor = Color.DarkOrange;

        try
        {
            AppendCoapLog("TX", $"PING (CON Empty) coap://{host}:{port}");
            var response = await _coapService.PingAsync(host, port, Math.Min(timeoutMs, 3000));
            if (response is not null)
            {
                AppendCoapLog("RX", $"PONG {response.Type} {response.CodeDescription} (MID={response.MessageId})");
                lblCoapStatus.Text = "Reachable";
                lblCoapStatus.ForeColor = Color.DarkGreen;
            }
            else
            {
                lblCoapStatus.Text = "Unreachable";
                lblCoapStatus.ForeColor = Color.DarkRed;
            }
        }
        finally
        {
            btnCoapPing.Enabled = true;
        }
    }

    private async void BtnCoapObserve_Click(object? sender, EventArgs e)
    {
        if (!TryGetCoapEndpoint(out string host, out int port, out int timeoutMs))
        {
            return;
        }

        string path = NormalizeCoapPath(txtCoapObservePath.Text.Trim());
        string key = $"{host}:{port}{path}";

        btnCoapObserve.Enabled = false;
        try
        {
            AppendCoapLog("SYS", $"Observe 등록 시도: coap://{key}");
            var response = await _coapService.StartObserveAsync(host, port, path, timeoutMs);
            if (response is not null)
            {
                string seq = response.ObserveSequence.HasValue ? $" seq={response.ObserveSequence.Value}" : string.Empty;
                string formatted = FormatPayload(response.PayloadText, chkCoapPrettyJson.Checked);
                if ((response.Code >> 5) == 2)
                {
                    if (!lstCoapObserved.Items.Contains(key))
                    {
                        lstCoapObserved.Items.Add(key);
                    }
                    AppendCoapLog("OBS", $"[{key}] 등록됨 {response.CodeDescription}{seq} {formatted}");
                }
                else
                {
                    AppendCoapLog("ERR", $"[{key}] Observe 거부됨: {response.CodeDescription} {formatted}");
                }
            }
        }
        finally
        {
            btnCoapObserve.Enabled = true;
        }
    }

    private async void BtnCoapUnobserve_Click(object? sender, EventArgs e)
    {
        string? key = lstCoapObserved.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(key))
        {
            if (int.TryParse(txtCoapPort.Text.Trim(), out int port))
            {
                key = $"{txtCoapHost.Text.Trim()}:{port}{NormalizeCoapPath(txtCoapObservePath.Text.Trim())}";
            }
        }

        if (string.IsNullOrWhiteSpace(key))
        {
            AppendCoapLog("ERR", "해제할 Observe 항목을 선택하거나 경로를 입력해 주세요.");
            return;
        }

        if (await _coapService.StopObserveAsync(key))
        {
            lstCoapObserved.Items.Remove(key);
            AppendCoapLog("SYS", $"Observe 해제 완료: {key}");
        }
        else
        {
            AppendCoapLog("ERR", $"활성 Observe 항목이 아닙니다: {key}");
        }
    }

    private void BtnCoapClear_Click(object? sender, EventArgs e)
    {
        txtCoapLog.Clear();
    }

    private void BtnCoapSave_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtCoapLog.Text))
        {
            AppendCoapLog("SYS", "저장할 로그가 없습니다.");
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Text Files (*.txt)|*.txt|Log Files (*.log)|*.log|All Files (*.*)|*.*",
            FileName = $"coap_log_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            try
            {
                File.WriteAllText(dialog.FileName, txtCoapLog.Text);
                AppendCoapLog("SYS", $"로그 저장 완료: {dialog.FileName}");
            }
            catch (Exception ex)
            {
                AppendCoapLog("ERR", $"로그 저장 실패: {ex.Message}");
            }
        }
    }

    private bool TryGetCoapEndpoint(out string host, out int port, out int timeoutMs)
    {
        host = txtCoapHost.Text.Trim();
        timeoutMs = 5000;

        if (!int.TryParse(txtCoapPort.Text.Trim(), out port) || port is < 1 or > 65535)
        {
            AppendCoapLog("ERR", "유효한 포트 번호(1~65535)를 입력해 주세요.");
            return false;
        }

        if (string.IsNullOrWhiteSpace(host))
        {
            AppendCoapLog("ERR", "Host를 입력해 주세요.");
            return false;
        }

        if (!int.TryParse(txtCoapTimeout.Text.Trim(), out timeoutMs) || timeoutMs < 500)
        {
            timeoutMs = 5000;
            txtCoapTimeout.Text = "5000";
        }

        return true;
    }

    private static string NormalizeCoapPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return "/";
        return path.StartsWith('/') ? path : "/" + path;
    }

    private static int? ParseCoapContentFormat(string? text) => text switch
    {
        "text/plain (0)" => 0,
        "application/link-format (40)" => 40,
        "application/xml (41)" => 41,
        "application/octet-stream (42)" => 42,
        "application/json (50)" => 50,
        "application/cbor (60)" => 60,
        _ => null
    };

    private void AppendCoapLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtCoapLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    // =========================================================================
    // Local CoAP Server Tab Handlers
    // =========================================================================

    private async void BtnCoapSrvToggle_Click(object? sender, EventArgs e)
    {
        btnCoapSrvToggle.Enabled = false;
        try
        {
            if (_coapServerService.IsRunning)
            {
                _coapServerService.Stop();
                AppendCoapSrvLog("SYS", "로컬 CoAP 서버가 중지되었습니다.");
                return;
            }

            if (!int.TryParse(txtCoapSrvPort.Text.Trim(), out int port) || port is < 1 or > 65535)
            {
                AppendCoapSrvLog("ERR", "유효한 포트 번호(1~65535)를 입력해 주세요.");
                return;
            }

            bool started = await _coapServerService.StartAsync(port);
            if (started)
            {
                string ipHint = MqttBrokerService.GetLocalIpHint();
                AppendCoapSrvLog("SYS", $"로컬 CoAP 서버 시작됨 (coap://{ipHint}:{port} / coap://localhost:{port})");
            }
        }
        finally
        {
            btnCoapSrvToggle.Enabled = true;
        }
    }

    private async void BtnCoapSrvPush_Click(object? sender, EventArgs e)
    {
        string path = txtCoapSrvPath.Text.Trim();
        if (string.IsNullOrWhiteSpace(path))
        {
            AppendCoapSrvLog("ERR", "리소스 Path를 입력해 주세요.");
            return;
        }

        string value = txtCoapSrvPayload.Text;
        int format = value.TrimStart().StartsWith('{') || value.TrimStart().StartsWith('[') ? 50 : 0;
        int notified = await _coapServerService.SetResourceAndNotifyAsync(path, value, format);
        string formatted = FormatPayload(value, chkCoapSrvPrettyJson.Checked);
        AppendCoapSrvLog("TX", $"리소스 저장 [{NormalizeCoapPath(path)}] (Observe 알림 {notified}건 전송) {formatted}");
    }

    private void LstCoapSrvResources_SelectedIndexChanged(object? sender, EventArgs e)
    {
        string? item = lstCoapSrvResources.SelectedItem?.ToString();
        if (string.IsNullOrWhiteSpace(item)) return;

        int sep = item.IndexOf(" = ", StringComparison.Ordinal);
        if (sep > 0)
        {
            txtCoapSrvPath.Text = item[..sep].Trim();
            txtCoapSrvPayload.Text = item[(sep + 3)..];
        }
    }

    private void RefreshCoapServerResources()
    {
        lstCoapSrvResources.BeginUpdate();
        try
        {
            lstCoapSrvResources.Items.Clear();
            foreach (var r in _coapServerService.GetResources())
            {
                lstCoapSrvResources.Items.Add($"{r.Path} = {r.Value}");
            }
        }
        finally
        {
            lstCoapSrvResources.EndUpdate();
        }
    }

    private void BtnCoapSrvClear_Click(object? sender, EventArgs e)
    {
        txtCoapSrvLog.Clear();
    }

    private void UpdateCoapServerUiState(bool running, string statusText)
    {
        btnCoapSrvToggle.Text = running ? "서버 중지" : "서버 시작";
        lblCoapSrvStatus.Text = statusText;
        lblCoapSrvStatus.ForeColor = running ? Color.DarkGreen : Color.DarkRed;
        txtCoapSrvPort.Enabled = !running;
    }

    private void AppendCoapSrvLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtCoapSrvLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    // =========================================================================
    // REST & WebSocket API Tester Tab Handlers
    // =========================================================================

    private string _restRespPretty = string.Empty;
    private string _restRespRaw = string.Empty;
    private string _restRespHeaders = string.Empty;

    private List<ApiKeyValue> GetActiveEnvVars()
    {
        string env = _settings.ApiActiveEnv;
        if (!_settings.ApiEnvs.TryGetValue(env, out var vars))
        {
            vars = [];
            _settings.ApiEnvs[env] = vars;
        }
        return vars;
    }

    private string GetSelectedAuthTypeKey() => cboRestAuthType.SelectedItem?.ToString() switch
    {
        "Bearer Token" => "bearer",
        "Basic Auth" => "basic",
        "API Key (Header)" => "apikey",
        _ => "none"
    };

    private void UpdateRestAuthFields()
    {
        string authKey = GetSelectedAuthTypeKey();
        switch (authKey)
        {
            case "bearer":
                lblRestAuth1.Visible = true;
                txtRestAuth1.Visible = true;
                lblRestAuth1.Text = "Token:";
                txtRestAuth1.UseSystemPasswordChar = false;
                txtRestAuth1.PlaceholderText = "Bearer Token 입력 ({{token}} 변수 사용 가능)";
                lblRestAuth2.Visible = false;
                txtRestAuth2.Visible = false;
                break;
            case "basic":
                lblRestAuth1.Visible = true;
                txtRestAuth1.Visible = true;
                lblRestAuth1.Text = "Username:";
                txtRestAuth1.UseSystemPasswordChar = false;
                txtRestAuth1.PlaceholderText = "Username";
                lblRestAuth2.Visible = true;
                txtRestAuth2.Visible = true;
                lblRestAuth2.Text = "Password:";
                txtRestAuth2.UseSystemPasswordChar = true;
                txtRestAuth2.PlaceholderText = "Password";
                break;
            case "apikey":
                lblRestAuth1.Visible = true;
                txtRestAuth1.Visible = true;
                lblRestAuth1.Text = "Header:";
                txtRestAuth1.UseSystemPasswordChar = false;
                txtRestAuth1.PlaceholderText = "X-API-Key";
                if (string.IsNullOrWhiteSpace(txtRestAuth1.Text)) txtRestAuth1.Text = "X-API-Key";
                lblRestAuth2.Visible = true;
                txtRestAuth2.Visible = true;
                lblRestAuth2.Text = "Value:";
                txtRestAuth2.UseSystemPasswordChar = false;
                txtRestAuth2.PlaceholderText = "API Key Value ({{api_key}} 변수 사용 가능)";
                break;
            default:
                lblRestAuth1.Visible = false;
                txtRestAuth1.Visible = false;
                lblRestAuth2.Visible = false;
                txtRestAuth2.Visible = false;
                break;
        }
    }

    private void UpdateRestResolvedUrl()
    {
        string activeEnv = _settings.ApiActiveEnv;
        lblRestEnvBadge.Text = $"Env: {activeEnv}";
        string raw = txtRestUrl.Text.Trim();
        string resolved = RestService.AppendQueryParams(raw, txtRestParams.Text, GetActiveEnvVars());
        lblRestResolvedUrl.Text = !string.Equals(raw, resolved, StringComparison.Ordinal) && resolved.Length > 0
            ? $"↳ {resolved}"
            : string.Empty;
    }

    private void TabRestSub_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (tabRestSub.SelectedTab == tabRestCollections) RenderRestCollections();
        else if (tabRestSub.SelectedTab == tabRestHistory) RenderRestHistory();
        else if (tabRestSub.SelectedTab == tabRestEnv) RenderRestEnvVars();
    }

    private void TxtRestUrl_TextChanged(object? sender, EventArgs e) => UpdateRestResolvedUrl();

    private void CboRestAuthType_SelectedIndexChanged(object? sender, EventArgs e) => UpdateRestAuthFields();

    private void BtnRestBodyPretty_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtRestBody.Text)) return;
        try
        {
            using var doc = JsonDocument.Parse(txtRestBody.Text);
            txtRestBody.Text = JsonSerializer.Serialize(doc, new JsonSerializerOptions { WriteIndented = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"유효한 JSON 형식이 아닙니다.\n{ex.Message}", "Pretty JSON", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void CboRestRespView_SelectedIndexChanged(object? sender, EventArgs e) => ApplyRestResponseView();

    private void ApplyRestResponseView()
    {
        txtRestLog.Text = cboRestRespView.SelectedItem?.ToString() switch
        {
            "Raw" => _restRespRaw,
            "Headers" => _restRespHeaders,
            _ => _restRespPretty
        };
    }

    private async void BtnRestSend_Click(object? sender, EventArgs e)
    {
        string method = cboRestMethod.SelectedItem?.ToString() ?? "GET";
        var envVars = GetActiveEnvVars();
        string finalUrl = RestService.AppendQueryParams(txtRestUrl.Text, txtRestParams.Text, envVars);
        if (string.IsNullOrWhiteSpace(finalUrl))
        {
            lblRestStatus.Text = "Error";
            lblRestStatus.ForeColor = Color.DarkRed;
            txtRestLog.Text = "요청할 URL을 입력해 주세요.";
            return;
        }

        if (!int.TryParse(txtRestTimeout.Text.Trim(), out int timeoutMs) || timeoutMs < 500)
        {
            timeoutMs = 15000;
            txtRestTimeout.Text = "15000";
        }

        string headersText = RestService.ResolveKeyValueLines(txtRestHeaders.Text, envVars);
        string bodyType = cboRestBodyType.SelectedItem?.ToString() ?? "none";
        string bodyText = bodyType == "none" ? string.Empty : RestService.ResolveVariables(txtRestBody.Text, envVars);
        string authType = GetSelectedAuthTypeKey();
        string auth1 = RestService.ResolveVariables(txtRestAuth1.Text, envVars);
        string auth2 = RestService.ResolveVariables(txtRestAuth2.Text, envVars);

        btnRestSend.Enabled = false;
        btnRestSend.Text = "전송 중...";
        lblRestStatus.Text = "Sending...";
        lblRestStatus.ForeColor = Color.FromArgb(29, 78, 216);
        lblRestElapsed.Text = "- ms";
        lblRestSize.Text = "- B";

        try
        {
            var result = await _restService.SendAsync(
                method,
                finalUrl,
                bodyType,
                headersText,
                bodyText,
                authType,
                auth1,
                auth2,
                timeoutMs,
                chkRestIgnoreSsl.Checked);

            lblRestStatus.Text = $"{result.StatusCode} {result.ReasonPhrase}".Trim();
            lblRestStatus.ForeColor = result.IsSuccess
                ? Color.DarkGreen
                : (result.StatusCode >= 400 ? Color.DarkRed : Color.DarkGoldenrod);
            lblRestElapsed.Text = $"{result.ElapsedMs} ms";
            lblRestSize.Text = result.SizeBytes >= 1024
                ? $"{result.SizeBytes / 1024.0:F1} KB"
                : $"{result.SizeBytes} B";

            _restRespRaw = result.Body;
            _restRespPretty = FormatPayload(result.Body, true);
            _restRespHeaders = result.HeadersText;
            ApplyRestResponseView();

            _settings.ApiHistory.Insert(0, new ApiHistoryItem
            {
                Proto = "http",
                Method = method,
                Url = finalUrl,
                StatusCode = result.StatusCode,
                ElapsedMs = result.ElapsedMs,
                Timestamp = DateTime.Now.ToString("HH:mm:ss")
            });
            if (_settings.ApiHistory.Count > 30)
            {
                _settings.ApiHistory.RemoveRange(30, _settings.ApiHistory.Count - 30);
            }
            _settings.Save();
        }
        catch (TaskCanceledException)
        {
            lblRestStatus.Text = "Timeout";
            lblRestStatus.ForeColor = Color.DarkRed;
            _restRespPretty = _restRespRaw = $"요청 시간 초과 ({timeoutMs}ms): {finalUrl}";
            _restRespHeaders = string.Empty;
            ApplyRestResponseView();
        }
        catch (Exception ex)
        {
            lblRestStatus.Text = "Error";
            lblRestStatus.ForeColor = Color.DarkRed;
            _restRespPretty = _restRespRaw = $"요청 오류: {ex.Message}";
            _restRespHeaders = string.Empty;
            ApplyRestResponseView();
        }
        finally
        {
            btnRestSend.Enabled = true;
            btnRestSend.Text = "Send";
        }
    }

    private void TxtRestUrl_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnRestSend_Click(sender, e);
        }
    }

    private void BtnRestClear_Click(object? sender, EventArgs e)
    {
        txtRestLog.Clear();
        _restRespPretty = string.Empty;
        _restRespRaw = string.Empty;
        _restRespHeaders = string.Empty;
        lblRestStatus.Text = "대기 중";
        lblRestStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblRestElapsed.Text = "- ms";
        lblRestSize.Text = "- B";
    }

    private void BtnRestCopy_Click(object? sender, EventArgs e)
    {
        if (!string.IsNullOrEmpty(txtRestLog.Text))
        {
            Clipboard.SetText(txtRestLog.Text);
        }
    }

    private void BtnRestSaveCol_Click(object? sender, EventArgs e)
    {
        string method = cboRestMethod.SelectedItem?.ToString() ?? "GET";
        string url = txtRestUrl.Text.Trim();
        string? name = PromptInput("컬렉션 저장", "저장할 이름을 입력하세요:", $"{method} {url}");
        if (string.IsNullOrWhiteSpace(name)) return;

        string authKey = GetSelectedAuthTypeKey();
        _settings.ApiCollections.Insert(0, new ApiCollectionItem
        {
            Name = name.Trim(),
            Proto = "http",
            Method = method,
            Url = url,
            ParamsText = txtRestParams.Text,
            AuthType = authKey,
            AuthValue1 = authKey == "basic" ? txtRestAuth1.Text : (authKey == "apikey" ? txtRestAuth1.Text : string.Empty),
            HeadersText = txtRestHeaders.Text,
            BodyType = cboRestBodyType.SelectedItem?.ToString() ?? "none",
            Body = txtRestBody.Text
        });
        _settings.Save();
        RenderRestCollections();
        MessageBox.Show("컬렉션에 저장되었습니다.", "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // --- WebSocket Handlers ---

    private async void BtnWsConnect_Click(object? sender, EventArgs e)
    {
        string url = RestService.ResolveVariables(txtWsUrl.Text.Trim(), GetActiveEnvVars());
        if (!int.TryParse(txtRestTimeout.Text.Trim(), out int timeoutMs) || timeoutMs < 1000)
        {
            timeoutMs = 10000;
        }
        await _wsService.ConnectAsync(url, chkRestIgnoreSsl.Checked, timeoutMs);
    }

    private async void BtnWsDisconnect_Click(object? sender, EventArgs e)
    {
        await _wsService.DisconnectAsync();
    }

    private async void BtnWsSend_Click(object? sender, EventArgs e)
    {
        await _wsService.SendAsync(txtWsMessage.Text);
    }

    private void TxtWsMessage_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            BtnWsSend_Click(sender, e);
        }
    }

    private void BtnWsClear_Click(object? sender, EventArgs e) => txtWsLog.Clear();

    private void BtnWsSaveCol_Click(object? sender, EventArgs e)
    {
        string url = txtWsUrl.Text.Trim();
        string? name = PromptInput("WebSocket 컬렉션 저장", "저장할 이름을 입력하세요:", $"WS {url}");
        if (string.IsNullOrWhiteSpace(name)) return;

        _settings.ApiCollections.Insert(0, new ApiCollectionItem
        {
            Name = name.Trim(),
            Proto = "ws",
            Method = "WS",
            Url = url
        });
        _settings.Save();
        RenderRestCollections();
        MessageBox.Show("컬렉션에 저장되었습니다.", "저장 완료", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void AppendWsLog(string tag, string message)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        txtWsLog.AppendText($"[{timestamp}] [{tag}] {message}{Environment.NewLine}");
    }

    // --- Collections Handlers ---

    private List<ApiCollectionItem> _filteredCollections = [];

    private void TxtColSearch_TextChanged(object? sender, EventArgs e) => RenderRestCollections();

    private void RenderRestCollections()
    {
        string q = txtColSearch.Text.Trim();
        _filteredCollections = _settings.ApiCollections
            .Where(c => string.IsNullOrEmpty(q) ||
                        c.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                        c.Url.Contains(q, StringComparison.OrdinalIgnoreCase))
            .ToList();

        lstRestCollections.BeginUpdate();
        try
        {
            lstRestCollections.Items.Clear();
            foreach (var c in _filteredCollections)
            {
                lstRestCollections.Items.Add($"[{c.Method,-7}] {c.Name}  —  {c.Url}");
            }
        }
        finally
        {
            lstRestCollections.EndUpdate();
        }
    }

    private void BtnColLoad_Click(object? sender, EventArgs e)
    {
        int idx = lstRestCollections.SelectedIndex;
        if (idx < 0 || idx >= _filteredCollections.Count) return;

        var c = _filteredCollections[idx];
        if (c.Proto == "ws")
        {
            txtWsUrl.Text = c.Url;
            tabRestSub.SelectedTab = tabRestWs;
        }
        else
        {
            cboRestMethod.SelectedItem = c.Method;
            txtRestUrl.Text = c.Url;
            txtRestParams.Text = c.ParamsText;
            txtRestHeaders.Text = c.HeadersText;
            cboRestBodyType.SelectedItem = string.IsNullOrWhiteSpace(c.BodyType) ? "none" : c.BodyType;
            txtRestBody.Text = c.Body;
            cboRestAuthType.SelectedItem = c.AuthType switch
            {
                "bearer" => "Bearer Token",
                "basic" => "Basic Auth",
                "apikey" => "API Key (Header)",
                _ => "No Auth"
            };
            txtRestAuth1.Text = c.AuthValue1;
            txtRestAuth2.Text = c.AuthValue2;
            UpdateRestAuthFields();
            UpdateRestResolvedUrl();
            tabRestSub.SelectedTab = tabRestHttp;
        }
    }

    private void BtnColDelete_Click(object? sender, EventArgs e)
    {
        int idx = lstRestCollections.SelectedIndex;
        if (idx < 0 || idx >= _filteredCollections.Count) return;

        var target = _filteredCollections[idx];
        _settings.ApiCollections.Remove(target);
        _settings.Save();
        RenderRestCollections();
    }

    // --- History Handlers ---

    private void RenderRestHistory()
    {
        lstRestHistory.BeginUpdate();
        try
        {
            lstRestHistory.Items.Clear();
            foreach (var h in _settings.ApiHistory)
            {
                lstRestHistory.Items.Add($"[{h.Method,-7}] {h.StatusCode} · {h.ElapsedMs}ms · {h.Timestamp}  —  {h.Url}");
            }
        }
        finally
        {
            lstRestHistory.EndUpdate();
        }
    }

    private void BtnHistLoad_Click(object? sender, EventArgs e)
    {
        int idx = lstRestHistory.SelectedIndex;
        if (idx < 0 || idx >= _settings.ApiHistory.Count) return;

        var h = _settings.ApiHistory[idx];
        cboRestMethod.SelectedItem = h.Method;
        txtRestUrl.Text = h.Url;
        UpdateRestResolvedUrl();
        tabRestSub.SelectedTab = tabRestHttp;
    }

    private void BtnHistClear_Click(object? sender, EventArgs e)
    {
        _settings.ApiHistory.Clear();
        _settings.Save();
        RenderRestHistory();
    }

    // --- Environment Handlers ---

    private void CboRestEnv_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _settings.ApiActiveEnv = cboRestEnv.SelectedItem?.ToString() ?? "Staging";
        RenderRestEnvVars();
        UpdateRestResolvedUrl();
    }

    private void RenderRestEnvVars()
    {
        var vars = GetActiveEnvVars();
        txtRestEnvVars.Text = string.Join(
            Environment.NewLine,
            vars.Select(v => $"{v.Key}={v.Value}"));
    }

    private void BtnRestEnvSave_Click(object? sender, EventArgs e)
    {
        string env = cboRestEnv.SelectedItem?.ToString() ?? "Staging";
        _settings.ApiActiveEnv = env;

        var vars = new List<ApiKeyValue>();
        foreach (string rawLine in txtRestEnvVars.Text.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            string line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;

            int eq = line.IndexOf('=');
            if (eq <= 0) continue;

            string key = line[..eq].Trim();
            string value = line[(eq + 1)..].Trim();
            if (!string.IsNullOrEmpty(key))
            {
                vars.Add(new ApiKeyValue { Key = key, Value = value });
            }
        }

        _settings.ApiEnvs[env] = vars;
        _settings.Save();
        UpdateRestResolvedUrl();
        MessageBox.Show($"{env} 환경변수가 저장되었습니다.", "환경변수 저장", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static string? PromptInput(string title, string prompt, string defaultValue)
    {
        using var dialog = new Form
        {
            Width = 460,
            Height = 160,
            Text = title,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };

        var lbl = new Label { Left = 14, Top = 14, Width = 415, Text = prompt };
        var txt = new TextBox { Left = 14, Top = 38, Width = 415, Text = defaultValue };
        var btnOk = new Button { Text = "확인", Left = 268, Width = 78, Top = 74, DialogResult = DialogResult.OK };
        var btnCancel = new Button { Text = "취소", Left = 351, Width = 78, Top = 74, DialogResult = DialogResult.Cancel };

        dialog.Controls.Add(lbl);
        dialog.Controls.Add(txt);
        dialog.Controls.Add(btnOk);
        dialog.Controls.Add(btnCancel);
        dialog.AcceptButton = btnOk;
        dialog.CancelButton = btnCancel;

        return dialog.ShowDialog() == DialogResult.OK ? txt.Text : null;
    }
}
