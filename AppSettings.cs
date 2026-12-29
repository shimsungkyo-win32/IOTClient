using System.Text.Json;

namespace IoTClient;

public sealed class ApiKeyValue
{
    public string Key { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class ApiCollectionItem
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string Name { get; set; } = string.Empty;
    public string Proto { get; set; } = "http"; // "http" or "ws"
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = string.Empty;
    public string ParamsText { get; set; } = string.Empty;
    public string AuthType { get; set; } = "none";
    public string AuthValue1 { get; set; } = string.Empty;
    public string AuthValue2 { get; set; } = string.Empty;
    public string HeadersText { get; set; } = string.Empty;
    public string BodyType { get; set; } = "none";
    public string Body { get; set; } = string.Empty;
}

public sealed class ApiHistoryItem
{
    public string Proto { get; set; } = "http";
    public string Method { get; set; } = "GET";
    public string Url { get; set; } = string.Empty;
    public int StatusCode { get; set; }
    public long ElapsedMs { get; set; }
    public string Timestamp { get; set; } = string.Empty;
}

public sealed class AppSettings
{
    private static readonly string SettingsFilePath =
        Path.Combine(AppContext.BaseDirectory, "settings.json");

    public string? LastComPort { get; set; }
    public int BaudRate { get; set; } = 115200;
    public string LineEnding { get; set; } = @"\n";

    public string RestMethod { get; set; } = "GET";
    public string RestUrl { get; set; } = "{{base_url}}/posts/1";
    public string RestParams { get; set; } = string.Empty;
    public string RestAuthType { get; set; } = "none";
    public string RestBearerToken { get; set; } = string.Empty;
    public string RestBasicUser { get; set; } = string.Empty;
    public string RestApiKeyName { get; set; } = "X-API-Key";
    public string RestBodyType { get; set; } = "json";
    public string RestContentType { get; set; } = "application/json";
    public string RestTimeoutMs { get; set; } = "15000";
    public string RestHeaders { get; set; } = string.Empty;
    public string RestBody { get; set; } = string.Empty;
    public bool RestPrettyJson { get; set; } = true;
    public bool RestIgnoreSsl { get; set; }

    public string WsUrl { get; set; } = "wss://ws.postman-echo.com/raw";
    public string WsMessage { get; set; } = "{\"ping\":\"hello PocketAPI\"}";

    public string ApiActiveEnv { get; set; } = "Staging";
    public Dictionary<string, List<ApiKeyValue>> ApiEnvs { get; set; } = new()
    {
        ["Dev"] = [new ApiKeyValue { Key = "base_url", Value = "http://localhost:8000" }],
        ["Staging"] = [new ApiKeyValue { Key = "base_url", Value = "https://jsonplaceholder.typicode.com" }],
        ["Prod"] = [new ApiKeyValue { Key = "base_url", Value = "https://jsonplaceholder.typicode.com" }]
    };

    public List<ApiCollectionItem> ApiCollections { get; set; } =
    [
        new ApiCollectionItem
        {
            Id = "c1",
            Name = "Get Posts (JSONPlaceholder)",
            Proto = "http",
            Method = "GET",
            Url = "{{base_url}}/posts",
            BodyType = "none"
        },
        new ApiCollectionItem
        {
            Id = "c2",
            Name = "Create Post",
            Proto = "http",
            Method = "POST",
            Url = "{{base_url}}/posts",
            BodyType = "json",
            Body = "{\r\n  \"title\": \"PocketAPI Test\",\r\n  \"body\": \"Hello World\",\r\n  \"userId\": 1\r\n}"
        },
        new ApiCollectionItem
        {
            Id = "c3",
            Name = "WebSocket Echo Test",
            Proto = "ws",
            Method = "WS",
            Url = "wss://ws.postman-echo.com/raw",
            BodyType = "none"
        }
    ];

    public List<ApiHistoryItem> ApiHistory { get; set; } = [];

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
