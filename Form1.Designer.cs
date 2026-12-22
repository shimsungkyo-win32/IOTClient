#nullable enable

namespace IoTClient;

partial class Form1
{
    private System.ComponentModel.IContainer? components = null;

    private TabControl tabControlMain = null!;
    private TabPage tabSerial = null!;
    private TabPage tabMqtt = null!;
    private TabPage tabBroker = null!;
    private TabPage tabIot = null!;
    private TabPage tabCoap = null!;
    private TabPage tabCoapServer = null!;

    // Serial Tab Controls
    private GroupBox grpSerialConn = null!;
    private Label lblComPort = null!;
    private ComboBox cboComPort = null!;
    private Button btnRefreshPorts = null!;
    private Label lblBaudRate = null!;
    private ComboBox cboBaudRate = null!;
    private Button btnSerialConnect = null!;
    private Label lblSerialStatus = null!;

    private GroupBox grpSerialSend = null!;
    private TableLayoutPanel tlpSerialSend = null!;
    private Label lblSerialMsg = null!;
    private TextBox txtSerialSend = null!;
    private Label lblLineEnding = null!;
    private ComboBox cboLineEnding = null!;
    private Button btnSerialSend = null!;

    private GroupBox grpSerialLog = null!;
    private Panel pnlSerialLogToolbar = null!;
    private Button btnSerialClear = null!;
    private Button btnSerialSave = null!;
    private CheckBox chkSerialHex = null!;
    private Label lblSerialRuleHint = null!;
    private Label lblSerialFilter = null!;
    private ComboBox cboSerialFilter = null!;
    private Label lblSerialSearch = null!;
    private TextBox txtSerialSearch = null!;
    private TextBox txtSerialLog = null!;

    // MQTT Tab Controls
    private GroupBox grpMqttConn = null!;
    private Label lblMqttHost = null!;
    private TextBox txtMqttHost = null!;
    private Label lblMqttPort = null!;
    private TextBox txtMqttPort = null!;
    private Label lblMqttClientId = null!;
    private TextBox txtMqttClientId = null!;
    private Label lblMqttUser = null!;
    private TextBox txtMqttUser = null!;
    private Label lblMqttPass = null!;
    private TextBox txtMqttPass = null!;
    private Button btnMqttConnect = null!;
    private Label lblMqttStatus = null!;
    private Label lblMqttTransport = null!;
    private ComboBox cboMqttTransport = null!;
    private Label lblMqttWsPath = null!;
    private TextBox txtMqttWsPath = null!;
    private CheckBox chkMqttTls = null!;
    private CheckBox chkMqttIgnoreCert = null!;
    private Label lblMqttCaCert = null!;
    private TextBox txtMqttCaCert = null!;
    private Button btnBrowseCaCert = null!;
    private Label lblMqttClientCert = null!;
    private TextBox txtMqttClientCert = null!;
    private Button btnBrowseClientCert = null!;
    private Button btnClearCerts = null!;

    private Panel pnlMqttActions = null!;
    private GroupBox grpMqttSub = null!;
    private Label lblSubTopic = null!;
    private TextBox txtSubTopic = null!;
    private Label lblSubQos = null!;
    private ComboBox cboSubQos = null!;
    private Button btnSubscribe = null!;
    private Button btnUnsubscribe = null!;
    private ListBox lstSubscribedTopics = null!;

    private GroupBox grpMqttPub = null!;
    private TableLayoutPanel tlpMqttPubTop = null!;
    private Label lblPubTopic = null!;
    private TextBox txtPubTopic = null!;
    private Label lblPubQos = null!;
    private ComboBox cboPubQos = null!;
    private CheckBox chkRetain = null!;
    private Button btnPublish = null!;
    private TextBox txtPubPayload = null!;

    private GroupBox grpMqttLog = null!;
    private Panel pnlMqttLogToolbar = null!;
    private CheckBox chkPrettyJson = null!;
    private Button btnMqttClear = null!;
    private TextBox txtMqttLog = null!;

    // Local MQTT Broker Tab Controls
    private GroupBox grpBrokerConfig = null!;
    private Label lblBrokerPort = null!;
    private TextBox txtBrokerPort = null!;
    private Label lblBrokerUser = null!;
    private TextBox txtBrokerUser = null!;
    private Label lblBrokerPass = null!;
    private TextBox txtBrokerPass = null!;
    private Button btnBrokerToggle = null!;
    private Label lblBrokerStatus = null!;
    private Label lblBrokerIp = null!;

    private Panel pnlBrokerMiddle = null!;
    private GroupBox grpBrokerClients = null!;
    private ListBox lstBrokerClients = null!;
    private GroupBox grpBrokerPub = null!;
    private TableLayoutPanel tlpBrokerPubTop = null!;
    private Label lblBrokerPubTopic = null!;
    private TextBox txtBrokerPubTopic = null!;
    private Label lblBrokerPubQos = null!;
    private ComboBox cboBrokerPubQos = null!;
    private CheckBox chkBrokerRetain = null!;
    private Button btnBrokerPublish = null!;
    private TextBox txtBrokerPubPayload = null!;

    private GroupBox grpBrokerLog = null!;
    private Panel pnlBrokerLogToolbar = null!;
    private CheckBox chkBrokerPrettyJson = null!;
    private Button btnBrokerClear = null!;
    private TextBox txtBrokerLog = null!;

    // IOT Device Tab Controls
    private GroupBox grpIotConn = null!;
    private Label lblIotHost = null!;
    private TextBox txtIotHost = null!;
    private Label lblIotPort = null!;
    private TextBox txtIotPort = null!;
    private Label lblIotClientId = null!;
    private TextBox txtIotClientId = null!;
    private Label lblIotUser = null!;
    private TextBox txtIotUser = null!;
    private Label lblIotPass = null!;
    private TextBox txtIotPass = null!;
    private Button btnIotConnect = null!;
    private Label lblIotStatus = null!;
    private Label lblIotCmdTopic = null!;
    private TextBox txtIotCmdTopic = null!;
    private Label lblIotCmdQos = null!;
    private ComboBox cboIotCmdQos = null!;
    private Label lblIotStatusTopic = null!;
    private TextBox txtIotStatusTopic = null!;
    private Label lblIotStatusQos = null!;
    private ComboBox cboIotStatusQos = null!;
    private CheckBox chkIotAutoAck = null!;

    private GroupBox grpIotState = null!;
    private Label lblIotPumpTitle = null!;
    private Label lblIotPumpValue = null!;
    private Label lblIotTempTitle = null!;
    private Label lblIotTempValue = null!;
    private Button btnIotTogglePump = null!;
    private Button btnIotSendStatus = null!;

    private GroupBox grpIotLog = null!;
    private Panel pnlIotLogToolbar = null!;
    private Button btnIotClear = null!;
    private TextBox txtIotLog = null!;

    // CoAP Tab Controls
    private GroupBox grpCoapConn = null!;
    private Label lblCoapPreset = null!;
    private ComboBox cboCoapPreset = null!;
    private Label lblCoapPresetHint = null!;
    private Label lblCoapHost = null!;
    private TextBox txtCoapHost = null!;
    private Label lblCoapPort = null!;
    private TextBox txtCoapPort = null!;
    private Label lblCoapType = null!;
    private ComboBox cboCoapType = null!;
    private Label lblCoapTimeout = null!;
    private TextBox txtCoapTimeout = null!;
    private Button btnCoapPing = null!;
    private Label lblCoapStatus = null!;
    private Label lblCoapMethod = null!;
    private ComboBox cboCoapMethod = null!;
    private Label lblCoapPath = null!;
    private TextBox txtCoapPath = null!;
    private Label lblCoapFormat = null!;
    private ComboBox cboCoapFormat = null!;
    private Button btnCoapSend = null!;

    private Panel pnlCoapActions = null!;
    private GroupBox grpCoapObserve = null!;
    private Label lblCoapObservePath = null!;
    private TextBox txtCoapObservePath = null!;
    private Button btnCoapObserve = null!;
    private Button btnCoapUnobserve = null!;
    private ListBox lstCoapObserved = null!;
    private GroupBox grpCoapPayload = null!;
    private TextBox txtCoapPayload = null!;

    private GroupBox grpCoapLog = null!;
    private Panel pnlCoapLogToolbar = null!;
    private Button btnCoapClear = null!;
    private CheckBox chkCoapPrettyJson = null!;
    private Button btnCoapSave = null!;
    private TextBox txtCoapLog = null!;

    // Local CoAP Server Tab Controls
    private GroupBox grpCoapSrvConfig = null!;
    private Label lblCoapSrvPort = null!;
    private TextBox txtCoapSrvPort = null!;
    private Button btnCoapSrvToggle = null!;
    private Label lblCoapSrvStatus = null!;
    private Label lblCoapSrvIp = null!;

    private Panel pnlCoapSrvMiddle = null!;
    private GroupBox grpCoapSrvState = null!;
    private ListBox lstCoapSrvResources = null!;
    private GroupBox grpCoapSrvNotify = null!;
    private TableLayoutPanel tlpCoapSrvNotifyTop = null!;
    private Label lblCoapSrvPath = null!;
    private TextBox txtCoapSrvPath = null!;
    private Button btnCoapSrvPush = null!;
    private TextBox txtCoapSrvPayload = null!;

    private GroupBox grpCoapSrvLog = null!;
    private Panel pnlCoapSrvLogToolbar = null!;
    private CheckBox chkCoapSrvPrettyJson = null!;
    private Button btnCoapSrvClear = null!;
    private TextBox txtCoapSrvLog = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabControlMain = new TabControl();
        tabSerial = new TabPage();
        tabMqtt = new TabPage();
        tabBroker = new TabPage();
        tabIot = new TabPage();
        tabCoap = new TabPage();
        tabCoapServer = new TabPage();

        // Serial Connection Group
        grpSerialConn = new GroupBox();
        lblComPort = new Label();
        cboComPort = new ComboBox();
        btnRefreshPorts = new Button();
        lblBaudRate = new Label();
        cboBaudRate = new ComboBox();
        btnSerialConnect = new Button();
        lblSerialStatus = new Label();

        // Serial Send Group
        grpSerialSend = new GroupBox();
        tlpSerialSend = new TableLayoutPanel();
        lblSerialMsg = new Label();
        txtSerialSend = new TextBox();
        lblLineEnding = new Label();
        cboLineEnding = new ComboBox();
        btnSerialSend = new Button();

        // Serial Log Group
        grpSerialLog = new GroupBox();
        pnlSerialLogToolbar = new Panel();
        btnSerialClear = new Button();
        btnSerialSave = new Button();
        chkSerialHex = new CheckBox();
        lblSerialRuleHint = new Label();
        lblSerialFilter = new Label();
        cboSerialFilter = new ComboBox();
        lblSerialSearch = new Label();
        txtSerialSearch = new TextBox();
        txtSerialLog = new TextBox();

        // MQTT Connection Group
        grpMqttConn = new GroupBox();
        lblMqttHost = new Label();
        txtMqttHost = new TextBox();
        lblMqttPort = new Label();
        txtMqttPort = new TextBox();
        lblMqttClientId = new Label();
        txtMqttClientId = new TextBox();
        lblMqttUser = new Label();
        txtMqttUser = new TextBox();
        lblMqttPass = new Label();
        txtMqttPass = new TextBox();
        btnMqttConnect = new Button();
        lblMqttStatus = new Label();
        lblMqttTransport = new Label();
        cboMqttTransport = new ComboBox();
        lblMqttWsPath = new Label();
        txtMqttWsPath = new TextBox();
        chkMqttTls = new CheckBox();
        chkMqttIgnoreCert = new CheckBox();
        lblMqttCaCert = new Label();
        txtMqttCaCert = new TextBox();
        btnBrowseCaCert = new Button();
        lblMqttClientCert = new Label();
        txtMqttClientCert = new TextBox();
        btnBrowseClientCert = new Button();
        btnClearCerts = new Button();

        // MQTT Actions Panel (Sub + Pub)
        pnlMqttActions = new Panel();
        grpMqttSub = new GroupBox();
        lblSubTopic = new Label();
        txtSubTopic = new TextBox();
        lblSubQos = new Label();
        cboSubQos = new ComboBox();
        btnSubscribe = new Button();
        btnUnsubscribe = new Button();
        lstSubscribedTopics = new ListBox();

        grpMqttPub = new GroupBox();
        tlpMqttPubTop = new TableLayoutPanel();
        lblPubTopic = new Label();
        txtPubTopic = new TextBox();
        lblPubQos = new Label();
        cboPubQos = new ComboBox();
        chkRetain = new CheckBox();
        btnPublish = new Button();
        txtPubPayload = new TextBox();

        // MQTT Log Group
        grpMqttLog = new GroupBox();
        pnlMqttLogToolbar = new Panel();
        chkPrettyJson = new CheckBox();
        btnMqttClear = new Button();
        txtMqttLog = new TextBox();

        // Local MQTT Broker Controls
        grpBrokerConfig = new GroupBox();
        lblBrokerPort = new Label();
        txtBrokerPort = new TextBox();
        lblBrokerUser = new Label();
        txtBrokerUser = new TextBox();
        lblBrokerPass = new Label();
        txtBrokerPass = new TextBox();
        btnBrokerToggle = new Button();
        lblBrokerStatus = new Label();
        lblBrokerIp = new Label();

        pnlBrokerMiddle = new Panel();
        grpBrokerClients = new GroupBox();
        lstBrokerClients = new ListBox();
        grpBrokerPub = new GroupBox();
        tlpBrokerPubTop = new TableLayoutPanel();
        lblBrokerPubTopic = new Label();
        txtBrokerPubTopic = new TextBox();
        lblBrokerPubQos = new Label();
        cboBrokerPubQos = new ComboBox();
        chkBrokerRetain = new CheckBox();
        btnBrokerPublish = new Button();
        txtBrokerPubPayload = new TextBox();

        grpBrokerLog = new GroupBox();
        pnlBrokerLogToolbar = new Panel();
        chkBrokerPrettyJson = new CheckBox();
        btnBrokerClear = new Button();
        txtBrokerLog = new TextBox();

        // IOT Device Controls
        grpIotConn = new GroupBox();
        lblIotHost = new Label();
        txtIotHost = new TextBox();
        lblIotPort = new Label();
        txtIotPort = new TextBox();
        lblIotClientId = new Label();
        txtIotClientId = new TextBox();
        lblIotUser = new Label();
        txtIotUser = new TextBox();
        lblIotPass = new Label();
        txtIotPass = new TextBox();
        btnIotConnect = new Button();
        lblIotStatus = new Label();
        lblIotCmdTopic = new Label();
        txtIotCmdTopic = new TextBox();
        lblIotCmdQos = new Label();
        cboIotCmdQos = new ComboBox();
        lblIotStatusTopic = new Label();
        txtIotStatusTopic = new TextBox();
        lblIotStatusQos = new Label();
        cboIotStatusQos = new ComboBox();
        chkIotAutoAck = new CheckBox();

        grpIotState = new GroupBox();
        lblIotPumpTitle = new Label();
        lblIotPumpValue = new Label();
        lblIotTempTitle = new Label();
        lblIotTempValue = new Label();
        btnIotTogglePump = new Button();
        btnIotSendStatus = new Button();

        grpIotLog = new GroupBox();
        pnlIotLogToolbar = new Panel();
        btnIotClear = new Button();
        txtIotLog = new TextBox();

        // CoAP Controls
        grpCoapConn = new GroupBox();
        lblCoapPreset = new Label();
        cboCoapPreset = new ComboBox();
        lblCoapPresetHint = new Label();
        lblCoapHost = new Label();
        txtCoapHost = new TextBox();
        lblCoapPort = new Label();
        txtCoapPort = new TextBox();
        lblCoapType = new Label();
        cboCoapType = new ComboBox();
        lblCoapTimeout = new Label();
        txtCoapTimeout = new TextBox();
        btnCoapPing = new Button();
        lblCoapStatus = new Label();
        lblCoapMethod = new Label();
        cboCoapMethod = new ComboBox();
        lblCoapPath = new Label();
        txtCoapPath = new TextBox();
        lblCoapFormat = new Label();
        cboCoapFormat = new ComboBox();
        btnCoapSend = new Button();

        pnlCoapActions = new Panel();
        grpCoapObserve = new GroupBox();
        lblCoapObservePath = new Label();
        txtCoapObservePath = new TextBox();
        btnCoapObserve = new Button();
        btnCoapUnobserve = new Button();
        lstCoapObserved = new ListBox();
        grpCoapPayload = new GroupBox();
        txtCoapPayload = new TextBox();

        grpCoapLog = new GroupBox();
        pnlCoapLogToolbar = new Panel();
        btnCoapClear = new Button();
        chkCoapPrettyJson = new CheckBox();
        btnCoapSave = new Button();
        txtCoapLog = new TextBox();

        // Local CoAP Server Controls
        grpCoapSrvConfig = new GroupBox();
        lblCoapSrvPort = new Label();
        txtCoapSrvPort = new TextBox();
        btnCoapSrvToggle = new Button();
        lblCoapSrvStatus = new Label();
        lblCoapSrvIp = new Label();

        pnlCoapSrvMiddle = new Panel();
        grpCoapSrvState = new GroupBox();
        lstCoapSrvResources = new ListBox();
        grpCoapSrvNotify = new GroupBox();
        tlpCoapSrvNotifyTop = new TableLayoutPanel();
        lblCoapSrvPath = new Label();
        txtCoapSrvPath = new TextBox();
        btnCoapSrvPush = new Button();
        txtCoapSrvPayload = new TextBox();

        grpCoapSrvLog = new GroupBox();
        pnlCoapSrvLogToolbar = new Panel();
        chkCoapSrvPrettyJson = new CheckBox();
        btnCoapSrvClear = new Button();
        txtCoapSrvLog = new TextBox();

        tabControlMain.SuspendLayout();
        tabSerial.SuspendLayout();
        tabMqtt.SuspendLayout();
        tabBroker.SuspendLayout();
        tabIot.SuspendLayout();
        tabCoap.SuspendLayout();
        tabCoapServer.SuspendLayout();
        grpSerialConn.SuspendLayout();
        grpSerialSend.SuspendLayout();
        grpSerialLog.SuspendLayout();
        pnlSerialLogToolbar.SuspendLayout();
        grpMqttConn.SuspendLayout();
        pnlMqttActions.SuspendLayout();
        grpMqttSub.SuspendLayout();
        grpMqttPub.SuspendLayout();
        grpMqttLog.SuspendLayout();
        pnlMqttLogToolbar.SuspendLayout();
        grpBrokerConfig.SuspendLayout();
        pnlBrokerMiddle.SuspendLayout();
        grpBrokerClients.SuspendLayout();
        grpBrokerPub.SuspendLayout();
        grpBrokerLog.SuspendLayout();
        pnlBrokerLogToolbar.SuspendLayout();
        grpIotConn.SuspendLayout();
        grpIotState.SuspendLayout();
        grpIotLog.SuspendLayout();
        pnlIotLogToolbar.SuspendLayout();
        grpCoapConn.SuspendLayout();
        pnlCoapActions.SuspendLayout();
        grpCoapObserve.SuspendLayout();
        grpCoapPayload.SuspendLayout();
        grpCoapLog.SuspendLayout();
        pnlCoapLogToolbar.SuspendLayout();
        grpCoapSrvConfig.SuspendLayout();
        pnlCoapSrvMiddle.SuspendLayout();
        grpCoapSrvState.SuspendLayout();
        grpCoapSrvNotify.SuspendLayout();
        grpCoapSrvLog.SuspendLayout();
        pnlCoapSrvLogToolbar.SuspendLayout();
        SuspendLayout();

        // 
        // tabControlMain
        // 
        tabControlMain.Controls.Add(tabSerial);
        tabControlMain.Controls.Add(tabMqtt);
        tabControlMain.Controls.Add(tabBroker);
        tabControlMain.Controls.Add(tabIot);
        tabControlMain.Controls.Add(tabCoap);
        tabControlMain.Controls.Add(tabCoapServer);
        tabControlMain.Dock = DockStyle.Fill;
        tabControlMain.DrawMode = TabDrawMode.OwnerDrawFixed;
        tabControlMain.ItemSize = new Size(0, 34);
        tabControlMain.Location = new Point(0, 0);
        tabControlMain.Name = "tabControlMain";
        tabControlMain.Padding = new Point(14, 6);
        tabControlMain.SelectedIndex = 0;
        tabControlMain.Size = new Size(920, 680);
        tabControlMain.TabIndex = 0;
        tabControlMain.DrawItem += TabControlMain_DrawItem;

        // 
        // tabSerial
        // 
        tabSerial.Controls.Add(grpSerialLog);
        tabSerial.Controls.Add(grpSerialSend);
        tabSerial.Controls.Add(grpSerialConn);
        tabSerial.Padding = new Padding(8);
        tabSerial.Text = "Serial · 아두이노";
        tabSerial.UseVisualStyleBackColor = true;

        // 
        // grpSerialConn
        // 
        grpSerialConn.Controls.Add(lblComPort);
        grpSerialConn.Controls.Add(cboComPort);
        grpSerialConn.Controls.Add(btnRefreshPorts);
        grpSerialConn.Controls.Add(lblBaudRate);
        grpSerialConn.Controls.Add(cboBaudRate);
        grpSerialConn.Controls.Add(btnSerialConnect);
        grpSerialConn.Controls.Add(lblSerialStatus);
        grpSerialConn.Dock = DockStyle.Top;
        grpSerialConn.Height = 68;
        grpSerialConn.Text = "연결 설정";

        lblComPort.AutoSize = true;
        lblComPort.Location = new Point(14, 30);
        lblComPort.Text = "COM 포트:";

        cboComPort.DropDownStyle = ComboBoxStyle.DropDownList;
        cboComPort.Location = new Point(84, 26);
        cboComPort.Size = new Size(105, 23);

        btnRefreshPorts.Location = new Point(196, 25);
        btnRefreshPorts.Size = new Size(76, 26);
        btnRefreshPorts.Text = "새로고침";
        btnRefreshPorts.Click += BtnRefreshPorts_Click;

        lblBaudRate.AutoSize = true;
        lblBaudRate.Location = new Point(290, 30);
        lblBaudRate.Text = "Baud Rate:";

        cboBaudRate.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBaudRate.Location = new Point(365, 26);
        cboBaudRate.Size = new Size(95, 23);
        cboBaudRate.Items.AddRange(["9600", "19200", "38400", "57600", "115200"]);

        btnSerialConnect.Location = new Point(478, 25);
        btnSerialConnect.Size = new Size(95, 26);
        btnSerialConnect.Text = "연결";
        btnSerialConnect.Click += BtnSerialConnect_Click;

        lblSerialStatus.AutoSize = true;
        lblSerialStatus.Font = new Font(Font, FontStyle.Bold);
        lblSerialStatus.ForeColor = Color.DarkRed;
        lblSerialStatus.Location = new Point(588, 30);
        lblSerialStatus.Text = "Disconnected";

        // 
        // grpSerialSend
        // 
        grpSerialSend.Controls.Add(tlpSerialSend);
        grpSerialSend.Dock = DockStyle.Top;
        grpSerialSend.Height = 68;
        grpSerialSend.Padding = new Padding(8, 6, 8, 6);
        grpSerialSend.Text = "송신";

        tlpSerialSend.ColumnCount = 5;
        tlpSerialSend.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSerialSend.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpSerialSend.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpSerialSend.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
        tlpSerialSend.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 106F));
        tlpSerialSend.RowCount = 1;
        tlpSerialSend.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpSerialSend.Dock = DockStyle.Fill;
        tlpSerialSend.Controls.Add(lblSerialMsg, 0, 0);
        tlpSerialSend.Controls.Add(txtSerialSend, 1, 0);
        tlpSerialSend.Controls.Add(lblLineEnding, 2, 0);
        tlpSerialSend.Controls.Add(cboLineEnding, 3, 0);
        tlpSerialSend.Controls.Add(btnSerialSend, 4, 0);

        lblSerialMsg.Anchor = AnchorStyles.Left;
        lblSerialMsg.AutoSize = true;
        lblSerialMsg.Margin = new Padding(0, 0, 6, 0);
        lblSerialMsg.Text = "메시지:";

        txtSerialSend.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSerialSend.Margin = new Padding(0, 0, 10, 0);
        txtSerialSend.KeyDown += TxtSerialSend_KeyDown;

        lblLineEnding.Anchor = AnchorStyles.Left;
        lblLineEnding.AutoSize = true;
        lblLineEnding.Margin = new Padding(0, 0, 6, 0);
        lblLineEnding.Text = "줄바꿈:";

        cboLineEnding.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboLineEnding.DropDownStyle = ComboBoxStyle.DropDownList;
        cboLineEnding.Margin = new Padding(0, 0, 8, 0);
        cboLineEnding.Items.AddRange(["None", @"\n", @"\r\n"]);

        btnSerialSend.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnSerialSend.Height = 26;
        btnSerialSend.Margin = new Padding(0);
        btnSerialSend.Text = "전송";
        btnSerialSend.Click += BtnSerialSend_Click;

        // 
        // grpSerialLog
        // 
        grpSerialLog.Controls.Add(txtSerialLog);
        grpSerialLog.Controls.Add(pnlSerialLogToolbar);
        grpSerialLog.Dock = DockStyle.Fill;
        grpSerialLog.Padding = new Padding(8);
        grpSerialLog.Text = "수신 / 로그";

        pnlSerialLogToolbar.Controls.Add(txtSerialSearch);
        pnlSerialLogToolbar.Controls.Add(lblSerialSearch);
        pnlSerialLogToolbar.Controls.Add(cboSerialFilter);
        pnlSerialLogToolbar.Controls.Add(lblSerialFilter);
        pnlSerialLogToolbar.Controls.Add(lblSerialRuleHint);
        pnlSerialLogToolbar.Controls.Add(chkSerialHex);
        pnlSerialLogToolbar.Controls.Add(btnSerialClear);
        pnlSerialLogToolbar.Controls.Add(btnSerialSave);
        pnlSerialLogToolbar.Dock = DockStyle.Top;
        pnlSerialLogToolbar.Height = 64;

        btnSerialClear.Location = new Point(0, 2);
        btnSerialClear.Size = new Size(95, 26);
        btnSerialClear.Text = "로그 지우기";
        btnSerialClear.Click += BtnSerialClear_Click;

        btnSerialSave.Location = new Point(102, 2);
        btnSerialSave.Size = new Size(95, 26);
        btnSerialSave.Text = "파일 저장";
        btnSerialSave.Click += BtnSerialSave_Click;

        chkSerialHex.AutoSize = true;
        chkSerialHex.Location = new Point(210, 6);
        chkSerialHex.Text = "HEX 보기";

        lblSerialRuleHint.AutoSize = true;
        lblSerialRuleHint.ForeColor = Color.DimGray;
        lblSerialRuleHint.Location = new Point(296, 7);
        lblSerialRuleHint.Text = "규칙: [DATA] 데이터 | [INFO] 상태 | [WARN] 주의 | [ERR] 오류 | [DBG] 디버그";

        lblSerialFilter.AutoSize = true;
        lblSerialFilter.Location = new Point(0, 38);
        lblSerialFilter.Text = "필터:";

        cboSerialFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSerialFilter.Location = new Point(40, 34);
        cboSerialFilter.Size = new Size(110, 23);
        cboSerialFilter.Items.AddRange([
            "전체",
            "[DATA]",
            "[INFO]",
            "[WARN]",
            "[ERR]",
            "[DBG]",
            "TX만",
            "RX만"
        ]);
        cboSerialFilter.SelectedIndex = 0;
        cboSerialFilter.SelectedIndexChanged += SerialLogFilter_Changed;

        lblSerialSearch.AutoSize = true;
        lblSerialSearch.Location = new Point(164, 38);
        lblSerialSearch.Text = "검색:";

        txtSerialSearch.Location = new Point(204, 34);
        txtSerialSearch.Size = new Size(240, 23);
        txtSerialSearch.PlaceholderText = "포함할 문자열 입력";
        txtSerialSearch.TextChanged += SerialLogFilter_Changed;

        txtSerialLog.BackColor = Color.White;
        txtSerialLog.Dock = DockStyle.Fill;
        txtSerialLog.Font = new Font("Consolas", 9.5F);
        txtSerialLog.Multiline = true;
        txtSerialLog.ReadOnly = true;
        txtSerialLog.ScrollBars = ScrollBars.Vertical;

        // 
        // tabMqtt
        // 
        tabMqtt.Controls.Add(grpMqttLog);
        tabMqtt.Controls.Add(pnlMqttActions);
        tabMqtt.Controls.Add(grpMqttConn);
        tabMqtt.Padding = new Padding(8);
        tabMqtt.Text = "MQTT · 클라이언트";
        tabMqtt.UseVisualStyleBackColor = true;

        // 
        // grpMqttConn
        // 
        grpMqttConn.Controls.Add(lblMqttHost);
        grpMqttConn.Controls.Add(txtMqttHost);
        grpMqttConn.Controls.Add(lblMqttPort);
        grpMqttConn.Controls.Add(txtMqttPort);
        grpMqttConn.Controls.Add(lblMqttClientId);
        grpMqttConn.Controls.Add(txtMqttClientId);
        grpMqttConn.Controls.Add(lblMqttUser);
        grpMqttConn.Controls.Add(txtMqttUser);
        grpMqttConn.Controls.Add(lblMqttPass);
        grpMqttConn.Controls.Add(txtMqttPass);
        grpMqttConn.Controls.Add(btnMqttConnect);
        grpMqttConn.Controls.Add(lblMqttStatus);
        grpMqttConn.Controls.Add(lblMqttTransport);
        grpMqttConn.Controls.Add(cboMqttTransport);
        grpMqttConn.Controls.Add(lblMqttWsPath);
        grpMqttConn.Controls.Add(txtMqttWsPath);
        grpMqttConn.Controls.Add(chkMqttTls);
        grpMqttConn.Controls.Add(chkMqttIgnoreCert);
        grpMqttConn.Controls.Add(lblMqttCaCert);
        grpMqttConn.Controls.Add(txtMqttCaCert);
        grpMqttConn.Controls.Add(btnBrowseCaCert);
        grpMqttConn.Controls.Add(lblMqttClientCert);
        grpMqttConn.Controls.Add(txtMqttClientCert);
        grpMqttConn.Controls.Add(btnBrowseClientCert);
        grpMqttConn.Controls.Add(btnClearCerts);
        grpMqttConn.Dock = DockStyle.Top;
        grpMqttConn.Height = 164;
        grpMqttConn.Text = "연결 설정";

        lblMqttHost.AutoSize = true;
        lblMqttHost.Location = new Point(14, 28);
        lblMqttHost.Text = "Broker Host:";

        txtMqttHost.Location = new Point(98, 25);
        txtMqttHost.Size = new Size(200, 23);

        lblMqttPort.AutoSize = true;
        lblMqttPort.Location = new Point(314, 28);
        lblMqttPort.Text = "Port:";

        txtMqttPort.Location = new Point(352, 25);
        txtMqttPort.Size = new Size(70, 23);

        lblMqttClientId.AutoSize = true;
        lblMqttClientId.Location = new Point(440, 28);
        lblMqttClientId.Text = "Client ID:";

        txtMqttClientId.Location = new Point(504, 25);
        txtMqttClientId.Size = new Size(165, 23);

        lblMqttUser.AutoSize = true;
        lblMqttUser.Location = new Point(14, 62);
        lblMqttUser.Text = "Username:";

        txtMqttUser.Location = new Point(98, 59);
        txtMqttUser.Size = new Size(150, 23);

        lblMqttPass.AutoSize = true;
        lblMqttPass.Location = new Point(264, 62);
        lblMqttPass.Text = "Password:";

        txtMqttPass.Location = new Point(332, 59);
        txtMqttPass.Size = new Size(150, 23);
        txtMqttPass.UseSystemPasswordChar = true;

        btnMqttConnect.Location = new Point(504, 58);
        btnMqttConnect.Size = new Size(95, 26);
        btnMqttConnect.Text = "연결";
        btnMqttConnect.Click += BtnMqttConnect_Click;

        lblMqttStatus.AutoSize = true;
        lblMqttStatus.Font = new Font(Font, FontStyle.Bold);
        lblMqttStatus.ForeColor = Color.DarkRed;
        lblMqttStatus.Location = new Point(612, 63);
        lblMqttStatus.Text = "Disconnected";

        lblMqttTransport.AutoSize = true;
        lblMqttTransport.Location = new Point(14, 96);
        lblMqttTransport.Text = "전송 방식:";

        cboMqttTransport.DropDownStyle = ComboBoxStyle.DropDownList;
        cboMqttTransport.Location = new Point(98, 93);
        cboMqttTransport.Size = new Size(105, 23);
        cboMqttTransport.Items.AddRange(["TCP", "WebSocket"]);
        cboMqttTransport.SelectedIndexChanged += MqttTransportOrTls_Changed;

        lblMqttWsPath.AutoSize = true;
        lblMqttWsPath.Location = new Point(215, 96);
        lblMqttWsPath.Text = "WS Path:";

        txtMqttWsPath.Location = new Point(278, 93);
        txtMqttWsPath.Size = new Size(105, 23);

        chkMqttTls.AutoSize = true;
        chkMqttTls.Location = new Point(400, 95);
        chkMqttTls.Text = "SSL / TLS";
        chkMqttTls.CheckedChanged += MqttTransportOrTls_Changed;

        chkMqttIgnoreCert.AutoSize = true;
        chkMqttIgnoreCert.Location = new Point(496, 95);
        chkMqttIgnoreCert.Text = "인증서 검증 무시 (테스트용)";

        lblMqttCaCert.AutoSize = true;
        lblMqttCaCert.Location = new Point(14, 130);
        lblMqttCaCert.Text = "CA 인증서:";

        txtMqttCaCert.Location = new Point(98, 127);
        txtMqttCaCert.ReadOnly = true;
        txtMqttCaCert.Size = new Size(225, 23);

        btnBrowseCaCert.Location = new Point(329, 126);
        btnBrowseCaCert.Size = new Size(64, 25);
        btnBrowseCaCert.Text = "선택";
        btnBrowseCaCert.Click += BtnBrowseCaCert_Click;

        lblMqttClientCert.AutoSize = true;
        lblMqttClientCert.Location = new Point(408, 130);
        lblMqttClientCert.Text = "Client 인증서:";

        txtMqttClientCert.Location = new Point(500, 127);
        txtMqttClientCert.ReadOnly = true;
        txtMqttClientCert.Size = new Size(215, 23);

        btnBrowseClientCert.Location = new Point(721, 126);
        btnBrowseClientCert.Size = new Size(64, 25);
        btnBrowseClientCert.Text = "선택";
        btnBrowseClientCert.Click += BtnBrowseClientCert_Click;

        btnClearCerts.Location = new Point(792, 126);
        btnClearCerts.Size = new Size(68, 25);
        btnClearCerts.Text = "초기화";
        btnClearCerts.Click += BtnClearCerts_Click;

        // 
        // pnlMqttActions
        // 
        pnlMqttActions.Controls.Add(grpMqttPub);
        pnlMqttActions.Controls.Add(grpMqttSub);
        pnlMqttActions.Dock = DockStyle.Top;
        pnlMqttActions.Height = 205;
        pnlMqttActions.Padding = new Padding(0, 6, 0, 6);

        // 
        // grpMqttSub
        // 
        grpMqttSub.Controls.Add(lstSubscribedTopics);
        grpMqttSub.Controls.Add(btnUnsubscribe);
        grpMqttSub.Controls.Add(btnSubscribe);
        grpMqttSub.Controls.Add(cboSubQos);
        grpMqttSub.Controls.Add(lblSubQos);
        grpMqttSub.Controls.Add(txtSubTopic);
        grpMqttSub.Controls.Add(lblSubTopic);
        grpMqttSub.Dock = DockStyle.Left;
        grpMqttSub.Padding = new Padding(8);
        grpMqttSub.Size = new Size(370, 193);
        grpMqttSub.Text = "구독 (Subscribe)";

        lblSubTopic.AutoSize = true;
        lblSubTopic.Location = new Point(12, 28);
        lblSubTopic.Text = "토픽:";

        txtSubTopic.Location = new Point(54, 25);
        txtSubTopic.Size = new Size(205, 23);

        lblSubQos.AutoSize = true;
        lblSubQos.Location = new Point(268, 28);
        lblSubQos.Text = "QoS:";

        cboSubQos.DropDownStyle = ComboBoxStyle.DropDownList;
        cboSubQos.Location = new Point(304, 25);
        cboSubQos.Size = new Size(50, 23);
        cboSubQos.Items.AddRange(["0", "1", "2"]);

        btnSubscribe.Location = new Point(54, 56);
        btnSubscribe.Size = new Size(95, 26);
        btnSubscribe.Text = "구독";
        btnSubscribe.Click += BtnSubscribe_Click;

        btnUnsubscribe.Location = new Point(156, 56);
        btnUnsubscribe.Size = new Size(95, 26);
        btnUnsubscribe.Text = "구독 해제";
        btnUnsubscribe.Click += BtnUnsubscribe_Click;

        lstSubscribedTopics.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstSubscribedTopics.Location = new Point(12, 90);
        lstSubscribedTopics.Size = new Size(344, 92);

        // 
        // grpMqttPub
        // 
        grpMqttPub.Controls.Add(txtPubPayload);
        grpMqttPub.Controls.Add(tlpMqttPubTop);
        grpMqttPub.Dock = DockStyle.Fill;
        grpMqttPub.Padding = new Padding(8);
        grpMqttPub.Text = "발행 (Publish)";

        tlpMqttPubTop.ColumnCount = 6;
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpMqttPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        tlpMqttPubTop.RowCount = 1;
        tlpMqttPubTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpMqttPubTop.Dock = DockStyle.Top;
        tlpMqttPubTop.Height = 34;
        tlpMqttPubTop.Padding = new Padding(0, 0, 0, 4);
        tlpMqttPubTop.Controls.Add(lblPubTopic, 0, 0);
        tlpMqttPubTop.Controls.Add(txtPubTopic, 1, 0);
        tlpMqttPubTop.Controls.Add(lblPubQos, 2, 0);
        tlpMqttPubTop.Controls.Add(cboPubQos, 3, 0);
        tlpMqttPubTop.Controls.Add(chkRetain, 4, 0);
        tlpMqttPubTop.Controls.Add(btnPublish, 5, 0);

        lblPubTopic.Anchor = AnchorStyles.Left;
        lblPubTopic.AutoSize = true;
        lblPubTopic.Margin = new Padding(0, 0, 6, 0);
        lblPubTopic.Text = "토픽:";

        txtPubTopic.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtPubTopic.Margin = new Padding(0, 0, 8, 0);

        lblPubQos.Anchor = AnchorStyles.Left;
        lblPubQos.AutoSize = true;
        lblPubQos.Margin = new Padding(0, 0, 4, 0);
        lblPubQos.Text = "QoS:";

        cboPubQos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboPubQos.DropDownStyle = ComboBoxStyle.DropDownList;
        cboPubQos.Margin = new Padding(0, 0, 8, 0);
        cboPubQos.Items.AddRange(["0", "1", "2"]);

        chkRetain.Anchor = AnchorStyles.Left;
        chkRetain.AutoSize = true;
        chkRetain.Margin = new Padding(0, 0, 8, 0);
        chkRetain.Text = "Retain";

        btnPublish.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnPublish.Height = 26;
        btnPublish.Margin = new Padding(0);
        btnPublish.Text = "발행";
        btnPublish.Click += BtnPublish_Click;

        txtPubPayload.AcceptsReturn = true;
        txtPubPayload.Dock = DockStyle.Fill;
        txtPubPayload.Font = new Font("Consolas", 9.5F);
        txtPubPayload.Multiline = true;
        txtPubPayload.ScrollBars = ScrollBars.Vertical;

        // 
        // grpMqttLog
        // 
        grpMqttLog.Controls.Add(txtMqttLog);
        grpMqttLog.Controls.Add(pnlMqttLogToolbar);
        grpMqttLog.Dock = DockStyle.Fill;
        grpMqttLog.Padding = new Padding(8);
        grpMqttLog.Text = "수신 / 로그";

        pnlMqttLogToolbar.Controls.Add(chkPrettyJson);
        pnlMqttLogToolbar.Controls.Add(btnMqttClear);
        pnlMqttLogToolbar.Dock = DockStyle.Top;
        pnlMqttLogToolbar.Height = 32;

        btnMqttClear.Location = new Point(0, 2);
        btnMqttClear.Size = new Size(95, 26);
        btnMqttClear.Text = "로그 지우기";
        btnMqttClear.Click += BtnMqttClear_Click;

        chkPrettyJson.AutoSize = true;
        chkPrettyJson.Location = new Point(108, 6);
        chkPrettyJson.Text = "Pretty JSON";

        txtMqttLog.BackColor = Color.White;
        txtMqttLog.Dock = DockStyle.Fill;
        txtMqttLog.Font = new Font("Consolas", 9.5F);
        txtMqttLog.Multiline = true;
        txtMqttLog.ReadOnly = true;
        txtMqttLog.ScrollBars = ScrollBars.Vertical;

        // 
        // tabBroker
        // 
        tabBroker.Controls.Add(grpBrokerLog);
        tabBroker.Controls.Add(pnlBrokerMiddle);
        tabBroker.Controls.Add(grpBrokerConfig);
        tabBroker.Padding = new Padding(8);
        tabBroker.Text = "MQTT · 로컬 브로커";
        tabBroker.UseVisualStyleBackColor = true;

        // 
        // grpBrokerConfig
        // 
        grpBrokerConfig.Controls.Add(lblBrokerPort);
        grpBrokerConfig.Controls.Add(txtBrokerPort);
        grpBrokerConfig.Controls.Add(lblBrokerUser);
        grpBrokerConfig.Controls.Add(txtBrokerUser);
        grpBrokerConfig.Controls.Add(lblBrokerPass);
        grpBrokerConfig.Controls.Add(txtBrokerPass);
        grpBrokerConfig.Controls.Add(btnBrokerToggle);
        grpBrokerConfig.Controls.Add(lblBrokerStatus);
        grpBrokerConfig.Controls.Add(lblBrokerIp);
        grpBrokerConfig.Dock = DockStyle.Top;
        grpBrokerConfig.Height = 94;
        grpBrokerConfig.Text = "로컬 브로커 서버 설정 (인증 생략 시 익명 접속 허용)";

        lblBrokerPort.AutoSize = true;
        lblBrokerPort.Location = new Point(14, 30);
        lblBrokerPort.Text = "Port:";

        txtBrokerPort.Location = new Point(52, 26);
        txtBrokerPort.Size = new Size(64, 23);

        lblBrokerUser.AutoSize = true;
        lblBrokerUser.Location = new Point(130, 30);
        lblBrokerUser.Text = "Username:";

        txtBrokerUser.Location = new Point(204, 26);
        txtBrokerUser.Size = new Size(115, 23);

        lblBrokerPass.AutoSize = true;
        lblBrokerPass.Location = new Point(332, 30);
        lblBrokerPass.Text = "Password:";

        txtBrokerPass.Location = new Point(400, 26);
        txtBrokerPass.Size = new Size(115, 23);
        txtBrokerPass.UseSystemPasswordChar = true;

        btnBrokerToggle.Location = new Point(530, 25);
        btnBrokerToggle.Size = new Size(95, 26);
        btnBrokerToggle.Text = "서버 시작";
        btnBrokerToggle.Click += BtnBrokerToggle_Click;

        lblBrokerStatus.AutoSize = true;
        lblBrokerStatus.Font = new Font(Font, FontStyle.Bold);
        lblBrokerStatus.ForeColor = Color.DarkRed;
        lblBrokerStatus.Location = new Point(636, 30);
        lblBrokerStatus.Text = "Stopped";

        lblBrokerIp.AutoSize = true;
        lblBrokerIp.ForeColor = Color.DimGray;
        lblBrokerIp.Location = new Point(14, 64);
        lblBrokerIp.Text = "내 PC IP: 확인 중...";

        // 
        // pnlBrokerMiddle
        // 
        pnlBrokerMiddle.Controls.Add(grpBrokerPub);
        pnlBrokerMiddle.Controls.Add(grpBrokerClients);
        pnlBrokerMiddle.Dock = DockStyle.Top;
        pnlBrokerMiddle.Height = 200;
        pnlBrokerMiddle.Padding = new Padding(0, 6, 0, 6);

        // 
        // grpBrokerClients
        // 
        grpBrokerClients.Controls.Add(lstBrokerClients);
        grpBrokerClients.Dock = DockStyle.Left;
        grpBrokerClients.Padding = new Padding(8);
        grpBrokerClients.Width = 300;
        grpBrokerClients.Text = "접속 중인 클라이언트";

        lstBrokerClients.Dock = DockStyle.Fill;

        // 
        // grpBrokerPub
        // 
        grpBrokerPub.Controls.Add(txtBrokerPubPayload);
        grpBrokerPub.Controls.Add(tlpBrokerPubTop);
        grpBrokerPub.Dock = DockStyle.Fill;
        grpBrokerPub.Padding = new Padding(8);
        grpBrokerPub.Text = "브로커에서 발행 (Publish to Clients)";

        tlpBrokerPubTop.ColumnCount = 6;
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpBrokerPubTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 84F));
        tlpBrokerPubTop.RowCount = 1;
        tlpBrokerPubTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpBrokerPubTop.Dock = DockStyle.Top;
        tlpBrokerPubTop.Height = 34;
        tlpBrokerPubTop.Padding = new Padding(0, 0, 0, 4);
        tlpBrokerPubTop.Controls.Add(lblBrokerPubTopic, 0, 0);
        tlpBrokerPubTop.Controls.Add(txtBrokerPubTopic, 1, 0);
        tlpBrokerPubTop.Controls.Add(lblBrokerPubQos, 2, 0);
        tlpBrokerPubTop.Controls.Add(cboBrokerPubQos, 3, 0);
        tlpBrokerPubTop.Controls.Add(chkBrokerRetain, 4, 0);
        tlpBrokerPubTop.Controls.Add(btnBrokerPublish, 5, 0);

        lblBrokerPubTopic.Anchor = AnchorStyles.Left;
        lblBrokerPubTopic.AutoSize = true;
        lblBrokerPubTopic.Margin = new Padding(0, 0, 6, 0);
        lblBrokerPubTopic.Text = "토픽:";

        txtBrokerPubTopic.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtBrokerPubTopic.Margin = new Padding(0, 0, 8, 0);

        lblBrokerPubQos.Anchor = AnchorStyles.Left;
        lblBrokerPubQos.AutoSize = true;
        lblBrokerPubQos.Margin = new Padding(0, 0, 4, 0);
        lblBrokerPubQos.Text = "QoS:";

        cboBrokerPubQos.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cboBrokerPubQos.DropDownStyle = ComboBoxStyle.DropDownList;
        cboBrokerPubQos.Margin = new Padding(0, 0, 8, 0);
        cboBrokerPubQos.Items.AddRange(["0", "1", "2"]);

        chkBrokerRetain.Anchor = AnchorStyles.Left;
        chkBrokerRetain.AutoSize = true;
        chkBrokerRetain.Margin = new Padding(0, 0, 8, 0);
        chkBrokerRetain.Text = "Retain";

        btnBrokerPublish.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnBrokerPublish.Height = 26;
        btnBrokerPublish.Margin = new Padding(0);
        btnBrokerPublish.Text = "발행";
        btnBrokerPublish.Click += BtnBrokerPublish_Click;

        txtBrokerPubPayload.AcceptsReturn = true;
        txtBrokerPubPayload.Dock = DockStyle.Fill;
        txtBrokerPubPayload.Font = new Font("Consolas", 9.5F);
        txtBrokerPubPayload.Multiline = true;
        txtBrokerPubPayload.ScrollBars = ScrollBars.Vertical;

        // 
        // grpBrokerLog
        // 
        grpBrokerLog.Controls.Add(txtBrokerLog);
        grpBrokerLog.Controls.Add(pnlBrokerLogToolbar);
        grpBrokerLog.Dock = DockStyle.Fill;
        grpBrokerLog.Padding = new Padding(8);
        grpBrokerLog.Text = "브로커 트래픽 / 로그";

        pnlBrokerLogToolbar.Controls.Add(chkBrokerPrettyJson);
        pnlBrokerLogToolbar.Controls.Add(btnBrokerClear);
        pnlBrokerLogToolbar.Dock = DockStyle.Top;
        pnlBrokerLogToolbar.Height = 32;

        btnBrokerClear.Location = new Point(0, 2);
        btnBrokerClear.Size = new Size(95, 26);
        btnBrokerClear.Text = "로그 지우기";
        btnBrokerClear.Click += BtnBrokerClear_Click;

        chkBrokerPrettyJson.AutoSize = true;
        chkBrokerPrettyJson.Location = new Point(108, 6);
        chkBrokerPrettyJson.Text = "Pretty JSON";

        txtBrokerLog.BackColor = Color.White;
        txtBrokerLog.Dock = DockStyle.Fill;
        txtBrokerLog.Font = new Font("Consolas", 9.5F);
        txtBrokerLog.Multiline = true;
        txtBrokerLog.ReadOnly = true;
        txtBrokerLog.ScrollBars = ScrollBars.Vertical;

        // 
        // tabIot
        // 
        tabIot.Controls.Add(grpIotLog);
        tabIot.Controls.Add(grpIotState);
        tabIot.Controls.Add(grpIotConn);
        tabIot.Padding = new Padding(8);
        tabIot.Text = "IOT · 가상 장비";
        tabIot.UseVisualStyleBackColor = true;

        // 
        // grpIotConn
        // 
        grpIotConn.Controls.Add(lblIotHost);
        grpIotConn.Controls.Add(txtIotHost);
        grpIotConn.Controls.Add(lblIotPort);
        grpIotConn.Controls.Add(txtIotPort);
        grpIotConn.Controls.Add(lblIotClientId);
        grpIotConn.Controls.Add(txtIotClientId);
        grpIotConn.Controls.Add(lblIotUser);
        grpIotConn.Controls.Add(txtIotUser);
        grpIotConn.Controls.Add(lblIotPass);
        grpIotConn.Controls.Add(txtIotPass);
        grpIotConn.Controls.Add(btnIotConnect);
        grpIotConn.Controls.Add(lblIotStatus);
        grpIotConn.Controls.Add(lblIotCmdTopic);
        grpIotConn.Controls.Add(txtIotCmdTopic);
        grpIotConn.Controls.Add(lblIotCmdQos);
        grpIotConn.Controls.Add(cboIotCmdQos);
        grpIotConn.Controls.Add(lblIotStatusTopic);
        grpIotConn.Controls.Add(txtIotStatusTopic);
        grpIotConn.Controls.Add(lblIotStatusQos);
        grpIotConn.Controls.Add(cboIotStatusQos);
        grpIotConn.Controls.Add(chkIotAutoAck);
        grpIotConn.Dock = DockStyle.Top;
        grpIotConn.Height = 158;
        grpIotConn.Text = "가상 장비 연결 및 토픽 설정";

        lblIotHost.AutoSize = true;
        lblIotHost.Location = new Point(14, 28);
        lblIotHost.Text = "Broker Host:";

        txtIotHost.Location = new Point(98, 25);
        txtIotHost.Size = new Size(180, 23);

        lblIotPort.AutoSize = true;
        lblIotPort.Location = new Point(292, 28);
        lblIotPort.Text = "Port:";

        txtIotPort.Location = new Point(330, 25);
        txtIotPort.Size = new Size(64, 23);

        lblIotClientId.AutoSize = true;
        lblIotClientId.Location = new Point(410, 28);
        lblIotClientId.Text = "Client ID:";

        txtIotClientId.Location = new Point(474, 25);
        txtIotClientId.Size = new Size(175, 23);

        lblIotUser.AutoSize = true;
        lblIotUser.Location = new Point(14, 62);
        lblIotUser.Text = "Username:";

        txtIotUser.Location = new Point(98, 59);
        txtIotUser.Size = new Size(140, 23);

        lblIotPass.AutoSize = true;
        lblIotPass.Location = new Point(252, 62);
        lblIotPass.Text = "Password:";

        txtIotPass.Location = new Point(320, 59);
        txtIotPass.Size = new Size(140, 23);
        txtIotPass.UseSystemPasswordChar = true;

        btnIotConnect.Location = new Point(474, 58);
        btnIotConnect.Size = new Size(95, 26);
        btnIotConnect.Text = "연결";
        btnIotConnect.Click += BtnIotConnect_Click;

        lblIotStatus.AutoSize = true;
        lblIotStatus.Font = new Font(Font, FontStyle.Bold);
        lblIotStatus.ForeColor = Color.DarkRed;
        lblIotStatus.Location = new Point(582, 63);
        lblIotStatus.Text = "Disconnected";

        lblIotCmdTopic.AutoSize = true;
        lblIotCmdTopic.Location = new Point(14, 96);
        lblIotCmdTopic.Text = "수신(CMD) 토픽:";

        txtIotCmdTopic.Location = new Point(116, 93);
        txtIotCmdTopic.Size = new Size(175, 23);

        lblIotCmdQos.AutoSize = true;
        lblIotCmdQos.Location = new Point(299, 96);
        lblIotCmdQos.Text = "QoS:";

        cboIotCmdQos.DropDownStyle = ComboBoxStyle.DropDownList;
        cboIotCmdQos.Location = new Point(335, 93);
        cboIotCmdQos.Size = new Size(46, 23);
        cboIotCmdQos.Items.AddRange(["0", "1", "2"]);

        lblIotStatusTopic.AutoSize = true;
        lblIotStatusTopic.Location = new Point(395, 96);
        lblIotStatusTopic.Text = "응답(Status) 토픽:";

        txtIotStatusTopic.Location = new Point(509, 93);
        txtIotStatusTopic.Size = new Size(175, 23);

        lblIotStatusQos.AutoSize = true;
        lblIotStatusQos.Location = new Point(692, 96);
        lblIotStatusQos.Text = "QoS:";

        cboIotStatusQos.DropDownStyle = ComboBoxStyle.DropDownList;
        cboIotStatusQos.Location = new Point(728, 93);
        cboIotStatusQos.Size = new Size(46, 23);
        cboIotStatusQos.Items.AddRange(["0", "1", "2"]);

        chkIotAutoAck.AutoSize = true;
        chkIotAutoAck.Location = new Point(14, 127);
        chkIotAutoAck.Text = "수신 시 자동 ACK 응답";

        // 
        // grpIotState
        // 
        grpIotState.Controls.Add(lblIotPumpTitle);
        grpIotState.Controls.Add(lblIotPumpValue);
        grpIotState.Controls.Add(lblIotTempTitle);
        grpIotState.Controls.Add(lblIotTempValue);
        grpIotState.Controls.Add(btnIotTogglePump);
        grpIotState.Controls.Add(btnIotSendStatus);
        grpIotState.Dock = DockStyle.Top;
        grpIotState.Height = 76;
        grpIotState.Text = "가상 장비 상태 (펌프 / 목표 온도)";

        lblIotPumpTitle.AutoSize = true;
        lblIotPumpTitle.Location = new Point(14, 32);
        lblIotPumpTitle.Text = "펌프 릴레이:";

        lblIotPumpValue.AutoSize = false;
        lblIotPumpValue.BackColor = Color.Gainsboro;
        lblIotPumpValue.Font = new Font(Font, FontStyle.Bold);
        lblIotPumpValue.ForeColor = Color.DimGray;
        lblIotPumpValue.Location = new Point(98, 27);
        lblIotPumpValue.Size = new Size(70, 26);
        lblIotPumpValue.Text = "OFF";
        lblIotPumpValue.TextAlign = ContentAlignment.MiddleCenter;

        lblIotTempTitle.AutoSize = true;
        lblIotTempTitle.Location = new Point(195, 32);
        lblIotTempTitle.Text = "목표 온도:";

        lblIotTempValue.AutoSize = true;
        lblIotTempValue.Font = new Font(Font, FontStyle.Bold);
        lblIotTempValue.Location = new Point(268, 32);
        lblIotTempValue.Text = "0 °C";

        btnIotTogglePump.Location = new Point(360, 27);
        btnIotTogglePump.Size = new Size(120, 28);
        btnIotTogglePump.Text = "펌프 수동 전환";
        btnIotTogglePump.Click += BtnIotTogglePump_Click;

        btnIotSendStatus.Location = new Point(490, 27);
        btnIotSendStatus.Size = new Size(140, 28);
        btnIotSendStatus.Text = "현재 상태 수동 발행";
        btnIotSendStatus.Click += BtnIotSendStatus_Click;

        // 
        // grpIotLog
        // 
        grpIotLog.Controls.Add(txtIotLog);
        grpIotLog.Controls.Add(pnlIotLogToolbar);
        grpIotLog.Dock = DockStyle.Fill;
        grpIotLog.Padding = new Padding(8);
        grpIotLog.Text = "장비 동작 로그";

        pnlIotLogToolbar.Controls.Add(btnIotClear);
        pnlIotLogToolbar.Dock = DockStyle.Top;
        pnlIotLogToolbar.Height = 32;

        btnIotClear.Location = new Point(0, 2);
        btnIotClear.Size = new Size(95, 26);
        btnIotClear.Text = "로그 지우기";
        btnIotClear.Click += BtnIotClear_Click;

        txtIotLog.BackColor = Color.White;
        txtIotLog.Dock = DockStyle.Fill;
        txtIotLog.Font = new Font("Consolas", 9.5F);
        txtIotLog.Multiline = true;
        txtIotLog.ReadOnly = true;
        txtIotLog.ScrollBars = ScrollBars.Vertical;

        // 
        // tabCoap
        // 
        tabCoap.Controls.Add(grpCoapLog);
        tabCoap.Controls.Add(pnlCoapActions);
        tabCoap.Controls.Add(grpCoapConn);
        tabCoap.Padding = new Padding(8);
        tabCoap.Text = "CoAP · 클라이언트";
        tabCoap.UseVisualStyleBackColor = true;

        // 
        // grpCoapConn
        // 
        grpCoapConn.Controls.Add(lblCoapPreset);
        grpCoapConn.Controls.Add(cboCoapPreset);
        grpCoapConn.Controls.Add(lblCoapPresetHint);
        grpCoapConn.Controls.Add(lblCoapHost);
        grpCoapConn.Controls.Add(txtCoapHost);
        grpCoapConn.Controls.Add(lblCoapPort);
        grpCoapConn.Controls.Add(txtCoapPort);
        grpCoapConn.Controls.Add(lblCoapType);
        grpCoapConn.Controls.Add(cboCoapType);
        grpCoapConn.Controls.Add(lblCoapTimeout);
        grpCoapConn.Controls.Add(txtCoapTimeout);
        grpCoapConn.Controls.Add(btnCoapPing);
        grpCoapConn.Controls.Add(lblCoapStatus);
        grpCoapConn.Controls.Add(lblCoapMethod);
        grpCoapConn.Controls.Add(cboCoapMethod);
        grpCoapConn.Controls.Add(lblCoapPath);
        grpCoapConn.Controls.Add(txtCoapPath);
        grpCoapConn.Controls.Add(lblCoapFormat);
        grpCoapConn.Controls.Add(cboCoapFormat);
        grpCoapConn.Controls.Add(btnCoapSend);
        grpCoapConn.Dock = DockStyle.Top;
        grpCoapConn.Height = 132;
        grpCoapConn.Text = "CoAP (UDP / RFC 7252) 요청 설정";

        lblCoapPreset.AutoSize = true;
        lblCoapPreset.Location = new Point(14, 28);
        lblCoapPreset.Text = "서버 프리셋:";

        cboCoapPreset.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoapPreset.Location = new Point(92, 25);
        cboCoapPreset.Size = new Size(274, 23);
        cboCoapPreset.Items.AddRange([
            "직접 입력",
            "coap.me (5683)",
            "californium.eclipseprojects.io (5683)",
            "localhost (5683)"
        ]);
        cboCoapPreset.SelectedIndexChanged += CboCoapPreset_SelectedIndexChanged;

        lblCoapPresetHint.AutoSize = true;
        lblCoapPresetHint.ForeColor = Color.DimGray;
        lblCoapPresetHint.Location = new Point(380, 28);
        lblCoapPresetHint.Text = "선택 시 Host / Port / 추천 Path 자동 입력";

        lblCoapHost.AutoSize = true;
        lblCoapHost.Location = new Point(14, 62);
        lblCoapHost.Text = "Host:";

        txtCoapHost.Location = new Point(56, 59);
        txtCoapHost.Size = new Size(195, 23);

        lblCoapPort.AutoSize = true;
        lblCoapPort.Location = new Point(265, 62);
        lblCoapPort.Text = "Port:";

        txtCoapPort.Location = new Point(302, 59);
        txtCoapPort.Size = new Size(64, 23);

        lblCoapType.AutoSize = true;
        lblCoapType.Location = new Point(380, 62);
        lblCoapType.Text = "Type:";

        cboCoapType.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoapType.Location = new Point(422, 59);
        cboCoapType.Size = new Size(64, 23);
        cboCoapType.Items.AddRange(["CON", "NON"]);

        lblCoapTimeout.AutoSize = true;
        lblCoapTimeout.Location = new Point(498, 62);
        lblCoapTimeout.Text = "Timeout(ms):";

        txtCoapTimeout.Location = new Point(584, 59);
        txtCoapTimeout.Size = new Size(64, 23);

        btnCoapPing.Location = new Point(662, 58);
        btnCoapPing.Size = new Size(70, 26);
        btnCoapPing.Text = "Ping";
        btnCoapPing.Click += BtnCoapPing_Click;

        lblCoapStatus.AutoSize = true;
        lblCoapStatus.Font = new Font(Font, FontStyle.Bold);
        lblCoapStatus.ForeColor = Color.DimGray;
        lblCoapStatus.Location = new Point(744, 62);
        lblCoapStatus.Text = "Ready (UDP)";

        lblCoapMethod.AutoSize = true;
        lblCoapMethod.Location = new Point(14, 97);
        lblCoapMethod.Text = "Method:";

        cboCoapMethod.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoapMethod.Location = new Point(70, 94);
        cboCoapMethod.Size = new Size(80, 23);
        cboCoapMethod.Items.AddRange(["GET", "POST", "PUT", "DELETE"]);

        lblCoapPath.AutoSize = true;
        lblCoapPath.Location = new Point(164, 97);
        lblCoapPath.Text = "Path:";

        txtCoapPath.Location = new Point(202, 94);
        txtCoapPath.Size = new Size(265, 23);
        txtCoapPath.KeyDown += TxtCoapPath_KeyDown;

        lblCoapFormat.AutoSize = true;
        lblCoapFormat.Location = new Point(480, 97);
        lblCoapFormat.Text = "Format:";

        cboCoapFormat.DropDownStyle = ComboBoxStyle.DropDownList;
        cboCoapFormat.Location = new Point(530, 94);
        cboCoapFormat.Size = new Size(195, 23);
        cboCoapFormat.Items.AddRange([
            "application/json (50)",
            "text/plain (0)",
            "application/link-format (40)",
            "application/xml (41)",
            "application/octet-stream (42)",
            "application/cbor (60)",
            "None"
        ]);

        btnCoapSend.Location = new Point(738, 93);
        btnCoapSend.Size = new Size(96, 26);
        btnCoapSend.Text = "요청 전송";
        btnCoapSend.Click += BtnCoapSend_Click;

        // 
        // pnlCoapActions
        // 
        pnlCoapActions.Controls.Add(grpCoapPayload);
        pnlCoapActions.Controls.Add(grpCoapObserve);
        pnlCoapActions.Dock = DockStyle.Top;
        pnlCoapActions.Height = 205;
        pnlCoapActions.Padding = new Padding(0, 6, 0, 6);

        // 
        // grpCoapObserve
        // 
        grpCoapObserve.Controls.Add(lstCoapObserved);
        grpCoapObserve.Controls.Add(btnCoapUnobserve);
        grpCoapObserve.Controls.Add(btnCoapObserve);
        grpCoapObserve.Controls.Add(txtCoapObservePath);
        grpCoapObserve.Controls.Add(lblCoapObservePath);
        grpCoapObserve.Dock = DockStyle.Left;
        grpCoapObserve.Padding = new Padding(8);
        grpCoapObserve.Size = new Size(370, 193);
        grpCoapObserve.Text = "관찰 (Observe - RFC 7641)";

        lblCoapObservePath.AutoSize = true;
        lblCoapObservePath.Location = new Point(12, 28);
        lblCoapObservePath.Text = "Path:";

        txtCoapObservePath.Location = new Point(54, 25);
        txtCoapObservePath.Size = new Size(300, 23);

        btnCoapObserve.Location = new Point(54, 56);
        btnCoapObserve.Size = new Size(100, 26);
        btnCoapObserve.Text = "Observe 시작";
        btnCoapObserve.Click += BtnCoapObserve_Click;

        btnCoapUnobserve.Location = new Point(162, 56);
        btnCoapUnobserve.Size = new Size(90, 26);
        btnCoapUnobserve.Text = "해제";
        btnCoapUnobserve.Click += BtnCoapUnobserve_Click;

        lstCoapObserved.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstCoapObserved.Location = new Point(12, 90);
        lstCoapObserved.Size = new Size(344, 92);

        // 
        // grpCoapPayload
        // 
        grpCoapPayload.Controls.Add(txtCoapPayload);
        grpCoapPayload.Dock = DockStyle.Fill;
        grpCoapPayload.Padding = new Padding(8);
        grpCoapPayload.Text = "요청 Payload (POST / PUT)";

        txtCoapPayload.AcceptsReturn = true;
        txtCoapPayload.Dock = DockStyle.Fill;
        txtCoapPayload.Font = new Font("Consolas", 9.5F);
        txtCoapPayload.Multiline = true;
        txtCoapPayload.ScrollBars = ScrollBars.Vertical;

        // 
        // grpCoapLog
        // 
        grpCoapLog.Controls.Add(txtCoapLog);
        grpCoapLog.Controls.Add(pnlCoapLogToolbar);
        grpCoapLog.Dock = DockStyle.Fill;
        grpCoapLog.Padding = new Padding(8);
        grpCoapLog.Text = "응답 / 로그";

        pnlCoapLogToolbar.Controls.Add(btnCoapSave);
        pnlCoapLogToolbar.Controls.Add(chkCoapPrettyJson);
        pnlCoapLogToolbar.Controls.Add(btnCoapClear);
        pnlCoapLogToolbar.Dock = DockStyle.Top;
        pnlCoapLogToolbar.Height = 32;

        btnCoapClear.Location = new Point(0, 2);
        btnCoapClear.Size = new Size(95, 26);
        btnCoapClear.Text = "로그 지우기";
        btnCoapClear.Click += BtnCoapClear_Click;

        btnCoapSave.Location = new Point(102, 2);
        btnCoapSave.Size = new Size(95, 26);
        btnCoapSave.Text = "파일 저장";
        btnCoapSave.Click += BtnCoapSave_Click;

        chkCoapPrettyJson.AutoSize = true;
        chkCoapPrettyJson.Location = new Point(210, 6);
        chkCoapPrettyJson.Text = "Pretty JSON";

        txtCoapLog.BackColor = Color.White;
        txtCoapLog.Dock = DockStyle.Fill;
        txtCoapLog.Font = new Font("Consolas", 9.5F);
        txtCoapLog.Multiline = true;
        txtCoapLog.ReadOnly = true;
        txtCoapLog.ScrollBars = ScrollBars.Vertical;

        // 
        // tabCoapServer
        // 
        tabCoapServer.Controls.Add(grpCoapSrvLog);
        tabCoapServer.Controls.Add(pnlCoapSrvMiddle);
        tabCoapServer.Controls.Add(grpCoapSrvConfig);
        tabCoapServer.Padding = new Padding(8);
        tabCoapServer.Text = "CoAP · 로컬 서버";
        tabCoapServer.UseVisualStyleBackColor = true;

        // 
        // grpCoapSrvConfig
        // 
        grpCoapSrvConfig.Controls.Add(lblCoapSrvPort);
        grpCoapSrvConfig.Controls.Add(txtCoapSrvPort);
        grpCoapSrvConfig.Controls.Add(btnCoapSrvToggle);
        grpCoapSrvConfig.Controls.Add(lblCoapSrvStatus);
        grpCoapSrvConfig.Controls.Add(lblCoapSrvIp);
        grpCoapSrvConfig.Dock = DockStyle.Top;
        grpCoapSrvConfig.Height = 90;
        grpCoapSrvConfig.Text = "로컬 CoAP 서버 설정 (UDP / 기본 리소스: /test, /sensor/temp, /pump)";

        lblCoapSrvPort.AutoSize = true;
        lblCoapSrvPort.Location = new Point(14, 30);
        lblCoapSrvPort.Text = "Port:";

        txtCoapSrvPort.Location = new Point(52, 26);
        txtCoapSrvPort.Size = new Size(70, 23);

        btnCoapSrvToggle.Location = new Point(138, 25);
        btnCoapSrvToggle.Size = new Size(95, 26);
        btnCoapSrvToggle.Text = "서버 시작";
        btnCoapSrvToggle.Click += BtnCoapSrvToggle_Click;

        lblCoapSrvStatus.AutoSize = true;
        lblCoapSrvStatus.Font = new Font(Font, FontStyle.Bold);
        lblCoapSrvStatus.ForeColor = Color.DarkRed;
        lblCoapSrvStatus.Location = new Point(248, 30);
        lblCoapSrvStatus.Text = "Stopped";

        lblCoapSrvIp.AutoSize = true;
        lblCoapSrvIp.ForeColor = Color.DimGray;
        lblCoapSrvIp.Location = new Point(14, 62);
        lblCoapSrvIp.Text = "내 PC IP: 확인 중...";

        // 
        // pnlCoapSrvMiddle
        // 
        pnlCoapSrvMiddle.Controls.Add(grpCoapSrvNotify);
        pnlCoapSrvMiddle.Controls.Add(grpCoapSrvState);
        pnlCoapSrvMiddle.Dock = DockStyle.Top;
        pnlCoapSrvMiddle.Height = 200;
        pnlCoapSrvMiddle.Padding = new Padding(0, 6, 0, 6);

        // 
        // grpCoapSrvState
        // 
        grpCoapSrvState.Controls.Add(lstCoapSrvResources);
        grpCoapSrvState.Dock = DockStyle.Left;
        grpCoapSrvState.Padding = new Padding(8);
        grpCoapSrvState.Width = 360;
        grpCoapSrvState.Text = "등록된 리소스 (클릭 시 우측에 불러오기)";

        lstCoapSrvResources.Dock = DockStyle.Fill;
        lstCoapSrvResources.Font = new Font("Consolas", 9F);
        lstCoapSrvResources.SelectedIndexChanged += LstCoapSrvResources_SelectedIndexChanged;

        // 
        // grpCoapSrvNotify
        // 
        grpCoapSrvNotify.Controls.Add(txtCoapSrvPayload);
        grpCoapSrvNotify.Controls.Add(tlpCoapSrvNotifyTop);
        grpCoapSrvNotify.Dock = DockStyle.Fill;
        grpCoapSrvNotify.Padding = new Padding(8);
        grpCoapSrvNotify.Text = "리소스 값 변경 / Observe 알림 전송";

        tlpCoapSrvNotifyTop.ColumnCount = 3;
        tlpCoapSrvNotifyTop.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tlpCoapSrvNotifyTop.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpCoapSrvNotifyTop.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 118F));
        tlpCoapSrvNotifyTop.RowCount = 1;
        tlpCoapSrvNotifyTop.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpCoapSrvNotifyTop.Dock = DockStyle.Top;
        tlpCoapSrvNotifyTop.Height = 34;
        tlpCoapSrvNotifyTop.Padding = new Padding(0, 0, 0, 4);
        tlpCoapSrvNotifyTop.Controls.Add(lblCoapSrvPath, 0, 0);
        tlpCoapSrvNotifyTop.Controls.Add(txtCoapSrvPath, 1, 0);
        tlpCoapSrvNotifyTop.Controls.Add(btnCoapSrvPush, 2, 0);

        lblCoapSrvPath.Anchor = AnchorStyles.Left;
        lblCoapSrvPath.AutoSize = true;
        lblCoapSrvPath.Margin = new Padding(0, 0, 6, 0);
        lblCoapSrvPath.Text = "Path:";

        txtCoapSrvPath.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtCoapSrvPath.Margin = new Padding(0, 0, 8, 0);

        btnCoapSrvPush.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnCoapSrvPush.Height = 26;
        btnCoapSrvPush.Margin = new Padding(0);
        btnCoapSrvPush.Text = "저장 + 알림";
        btnCoapSrvPush.Click += BtnCoapSrvPush_Click;

        txtCoapSrvPayload.AcceptsReturn = true;
        txtCoapSrvPayload.Dock = DockStyle.Fill;
        txtCoapSrvPayload.Font = new Font("Consolas", 9.5F);
        txtCoapSrvPayload.Multiline = true;
        txtCoapSrvPayload.ScrollBars = ScrollBars.Vertical;

        // 
        // grpCoapSrvLog
        // 
        grpCoapSrvLog.Controls.Add(txtCoapSrvLog);
        grpCoapSrvLog.Controls.Add(pnlCoapSrvLogToolbar);
        grpCoapSrvLog.Dock = DockStyle.Fill;
        grpCoapSrvLog.Padding = new Padding(8);
        grpCoapSrvLog.Text = "서버 요청 / 로그";

        pnlCoapSrvLogToolbar.Controls.Add(chkCoapSrvPrettyJson);
        pnlCoapSrvLogToolbar.Controls.Add(btnCoapSrvClear);
        pnlCoapSrvLogToolbar.Dock = DockStyle.Top;
        pnlCoapSrvLogToolbar.Height = 32;

        btnCoapSrvClear.Location = new Point(0, 2);
        btnCoapSrvClear.Size = new Size(95, 26);
        btnCoapSrvClear.Text = "로그 지우기";
        btnCoapSrvClear.Click += BtnCoapSrvClear_Click;

        chkCoapSrvPrettyJson.AutoSize = true;
        chkCoapSrvPrettyJson.Location = new Point(108, 6);
        chkCoapSrvPrettyJson.Text = "Pretty JSON";

        txtCoapSrvLog.BackColor = Color.White;
        txtCoapSrvLog.Dock = DockStyle.Fill;
        txtCoapSrvLog.Font = new Font("Consolas", 9.5F);
        txtCoapSrvLog.Multiline = true;
        txtCoapSrvLog.ReadOnly = true;
        txtCoapSrvLog.ScrollBars = ScrollBars.Vertical;

        // 
        // Form1
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(920, 680);
        MinimumSize = new Size(820, 600);
        Controls.Add(tabControlMain);
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "IoT Client";
        FormClosing += Form1_FormClosing;

        tabControlMain.ResumeLayout(false);
        tabSerial.ResumeLayout(false);
        tabMqtt.ResumeLayout(false);
        tabBroker.ResumeLayout(false);
        tabIot.ResumeLayout(false);
        tabCoap.ResumeLayout(false);
        tabCoapServer.ResumeLayout(false);
        grpSerialConn.ResumeLayout(false);
        grpSerialConn.PerformLayout();
        grpSerialSend.ResumeLayout(false);
        grpSerialSend.PerformLayout();
        grpSerialLog.ResumeLayout(false);
        grpSerialLog.PerformLayout();
        pnlSerialLogToolbar.ResumeLayout(false);
        pnlSerialLogToolbar.PerformLayout();
        grpMqttConn.ResumeLayout(false);
        grpMqttConn.PerformLayout();
        pnlMqttActions.ResumeLayout(false);
        grpMqttSub.ResumeLayout(false);
        grpMqttSub.PerformLayout();
        grpMqttPub.ResumeLayout(false);
        grpMqttPub.PerformLayout();
        grpMqttLog.ResumeLayout(false);
        grpMqttLog.PerformLayout();
        pnlMqttLogToolbar.ResumeLayout(false);
        pnlMqttLogToolbar.PerformLayout();
        grpBrokerConfig.ResumeLayout(false);
        grpBrokerConfig.PerformLayout();
        pnlBrokerMiddle.ResumeLayout(false);
        grpBrokerClients.ResumeLayout(false);
        grpBrokerPub.ResumeLayout(false);
        grpBrokerPub.PerformLayout();
        grpBrokerLog.ResumeLayout(false);
        grpBrokerLog.PerformLayout();
        pnlBrokerLogToolbar.ResumeLayout(false);
        pnlBrokerLogToolbar.PerformLayout();
        grpIotConn.ResumeLayout(false);
        grpIotConn.PerformLayout();
        grpIotState.ResumeLayout(false);
        grpIotState.PerformLayout();
        grpIotLog.ResumeLayout(false);
        grpIotLog.PerformLayout();
        pnlIotLogToolbar.ResumeLayout(false);
        grpCoapConn.ResumeLayout(false);
        grpCoapConn.PerformLayout();
        pnlCoapActions.ResumeLayout(false);
        grpCoapObserve.ResumeLayout(false);
        grpCoapObserve.PerformLayout();
        grpCoapPayload.ResumeLayout(false);
        grpCoapPayload.PerformLayout();
        grpCoapLog.ResumeLayout(false);
        grpCoapLog.PerformLayout();
        pnlCoapLogToolbar.ResumeLayout(false);
        pnlCoapLogToolbar.PerformLayout();
        grpCoapSrvConfig.ResumeLayout(false);
        grpCoapSrvConfig.PerformLayout();
        pnlCoapSrvMiddle.ResumeLayout(false);
        grpCoapSrvState.ResumeLayout(false);
        grpCoapSrvNotify.ResumeLayout(false);
        grpCoapSrvNotify.PerformLayout();
        grpCoapSrvLog.ResumeLayout(false);
        grpCoapSrvLog.PerformLayout();
        pnlCoapSrvLogToolbar.ResumeLayout(false);
        pnlCoapSrvLogToolbar.PerformLayout();
        ResumeLayout(false);
    }
}
