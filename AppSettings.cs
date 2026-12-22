using System.Text.Json;

namespace IoTClient;

public sealed class AppSettings
{
    private static readonly string SettingsFilePath =
        Path.Combine(AppContext.BaseDirectory, "settings.json");

    public string? LastComPort { get; set; }
    public int BaudRate { get; set; } = 115200;
    public string LineEnding { get; set; } = @"\n";

    public string MqttHost { get; set; } = "localhost";
    public string MqttPort { get; set; } = "1883";
    public string MqttUsername { get; set; } = string.Empty;
    public string MqttTransport { get; set; } = "TCP";
    public string MqttWsPath { get; set; } = "/mqtt";
    public bool MqttUseTls { get; set; }
    public bool MqttIgnoreCert { get; set; }
    public string MqttCaCertPath { get; set; } = string.Empty;
    public string MqttClientCertPath { get; set; } = string.Empty;
    public string LastSubTopic { get; set; } = "test/#";
    public string LastPubTopic { get; set; } = "test/topic";
    public bool PrettyJson { get; set; } = true;

    public string BrokerPort { get; set; } = "1883";
    public string BrokerUsername { get; set; } = string.Empty;
    public string LastBrokerPubTopic { get; set; } = "test/cmd";

    public string IotHost { get; set; } = "192.168.0.10";
    public string IotPort { get; set; } = "1883";
    public string IotClientId { get; set; } = "cs_iot_device_01";
    public string IotUsername { get; set; } = "user01";
    public string IotCmdTopic { get; set; } = "user01/device/01/cmd";
    public string IotCmdQos { get; set; } = "1";
    public string IotStatusTopic { get; set; } = "user01/device/01/status";
    public string IotStatusQos { get; set; } = "0";
    public bool IotAutoAck { get; set; } = true;

    public string CoapHost { get; set; } = "localhost";
    public string CoapPort { get; set; } = "5683";
    public string CoapPath { get; set; } = "/.well-known/core";
    public string CoapMethod { get; set; } = "GET";
    public string CoapMsgType { get; set; } = "CON";
    public string CoapContentFormat { get; set; } = "application/json (50)";
    public string CoapTimeoutMs { get; set; } = "5000";
    public string CoapObservePath { get; set; } = "/sensor/temp";
    public bool CoapPrettyJson { get; set; } = true;

    public string CoapServerPort { get; set; } = "5683";
    public string CoapServerNotifyPath { get; set; } = "/sensor/temp";
    public bool CoapServerPrettyJson { get; set; } = true;

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(SettingsFilePath))
            {
                string json = File.ReadAllText(SettingsFilePath);
                return JsonSerializer.Deserialize<AppSettings>(json) ?? new AppSettings();
            }
        }
        catch
        {
            // Return defaults if settings file is corrupted or unreadable
        }

        return new AppSettings();
    }

    public void Save()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(this, options);
            File.WriteAllText(SettingsFilePath, json);
        }
        catch
        {
            // Ignore settings write errors on exit
        }
    }
}
