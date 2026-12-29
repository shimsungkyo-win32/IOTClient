using System.Diagnostics;
using System.Net.Http.Headers;
using System.Text;

namespace IoTClient;

public sealed record RestResponseResult(
    int StatusCode,
    string ReasonPhrase,
    bool IsSuccess,
    long ElapsedMs,
    long SizeBytes,
    string ContentType,
    string HeadersText,
    string Body);

public sealed class RestService : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly HttpClient _insecureHttpClient;
    private bool _disposed;

    public RestService()
    {
        _httpClient = new HttpClient
        {
            Timeout = Timeout.InfiniteTimeSpan
        };

        var insecureHandler = new SocketsHttpHandler
        {
            SslOptions =
            {
                RemoteCertificateValidationCallback = (_, _, _, _) => true
            }
        };

        _insecureHttpClient = new HttpClient(insecureHandler)
        {
            Timeout = Timeout.InfiniteTimeSpan
        };
    }

    public async Task<RestResponseResult> SendAsync(
        string methodText,
        string url,
        string bodyType,
        string headersText,
        string body,
        string authType = "none",
        string authValue1 = "",
        string authValue2 = "",
        int timeoutMs = 15000,
        bool ignoreSslErrors = false,
        CancellationToken cancellationToken = default)
    {
        if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            throw new ArgumentException("유효한 http:// 또는 https:// URL을 입력해 주세요.");
        }

        var method = new HttpMethod(methodText.Trim().ToUpperInvariant());
        using var request = new HttpRequestMessage(method, uri);

        string? explicitContentType = null;
        if (!string.IsNullOrWhiteSpace(headersText))
        {
            foreach (string rawLine in headersText.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
            {
                string line = rawLine.Trim();
                if (line.Length == 0 || line.StartsWith('#')) continue;

                int colonIdx = line.IndexOf(':');
                if (colonIdx <= 0) continue;

                string name = line[..colonIdx].Trim();
                string value = line[(colonIdx + 1)..].Trim();
                if (name.Equals("Content-Type", StringComparison.OrdinalIgnoreCase))
                {
                    explicitContentType = value;
                    continue;
                }

                request.Headers.TryAddWithoutValidation(name, value);
            }
        }

        // Apply Auth header
        switch (authType.Trim().ToLowerInvariant())
        {
            case "bearer":
                if (!string.IsNullOrWhiteSpace(authValue1))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", authValue1.Trim());
                }
                break;
            case "basic":
                string rawCreds = $"{authValue1}:{authValue2}";
                string b64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(rawCreds));
                request.Headers.Authorization = new AuthenticationHeaderValue("Basic", b64);
                break;
            case "apikey":
                string keyName = string.IsNullOrWhiteSpace(authValue1) ? "X-API-Key" : authValue1.Trim();
                if (!string.IsNullOrWhiteSpace(authValue2))
                {
                    request.Headers.TryAddWithoutValidation(keyName, authValue2.Trim());
                }
                break;
        }

        string effectiveBodyType = bodyType.Trim().ToLowerInvariant();
        if (method != HttpMethod.Get && method != HttpMethod.Head && effectiveBodyType != "none" && (!string.IsNullOrEmpty(body) || explicitContentType is not null))
        {
            string mediaType = explicitContentType ?? effectiveBodyType switch
            {
                "json" => "application/json",
                "form" => "application/x-www-form-urlencoded",
                _ => "text/plain"
            };
            request.Content = new StringContent(body ?? string.Empty, Encoding.UTF8);
            request.Content.Headers.ContentType = MediaTypeHeaderValue.Parse(mediaType);
        }

        using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        cts.CancelAfter(Math.Clamp(timeoutMs, 500, 120000));

        var client = ignoreSslErrors ? _insecureHttpClient : _httpClient;
        var sw = Stopwatch.StartNew();
        using var response = await client.SendAsync(request, HttpCompletionOption.ResponseContentRead, cts.Token);
        byte[] responseBytes = await response.Content.ReadAsByteArrayAsync(cts.Token);
        string responseBody = Encoding.UTF8.GetString(responseBytes);
        sw.Stop();

        var headerLines = new List<string>();
        foreach (var h in response.Headers)
        {
            headerLines.Add($"{h.Key}: {string.Join(", ", h.Value)}");
        }
        foreach (var h in response.Content.Headers)
        {
            headerLines.Add($"{h.Key}: {string.Join(", ", h.Value)}");
        }

        string responseContentType = response.Content.Headers.ContentType?.MediaType ?? string.Empty;
        return new RestResponseResult(
            (int)response.StatusCode,
            response.ReasonPhrase ?? string.Empty,
            response.IsSuccessStatusCode,
            sw.ElapsedMilliseconds,
            responseBytes.LongLength,
            responseContentType,
            string.Join(Environment.NewLine, headerLines),
            responseBody);
    }

    public static string ResolveVariables(string? input, IEnumerable<ApiKeyValue> vars)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        string result = input;
        foreach (var item in vars)
        {
            if (!string.IsNullOrWhiteSpace(item.Key))
            {
                result = result.Replace("{{" + item.Key.Trim() + "}}", item.Value ?? string.Empty, StringComparison.Ordinal);
            }
        }
        return result;
    }

    public static string AppendQueryParams(string baseUrl, string paramsText, IEnumerable<ApiKeyValue> vars)
    {
        string resolvedBase = ResolveVariables(baseUrl, vars).Trim();
        if (string.IsNullOrWhiteSpace(paramsText)) return resolvedBase;

        var pairs = new List<string>();
        foreach (string rawLine in paramsText.Split(["\r\n", "\n"], StringSplitOptions.RemoveEmptyEntries))
        {
            string line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#')) continue;

            int sep = line.IndexOf('=');
            if (sep < 0) sep = line.IndexOf(':');
            if (sep <= 0) continue;

            string key = ResolveVariables(line[..sep].Trim(), vars);
            string value = ResolveVariables(line[(sep + 1)..].Trim(), vars);
            if (!string.IsNullOrEmpty(key))
            {
                pairs.Add($"{Uri.EscapeDataString(key)}={Uri.EscapeDataString(value)}");
            }
        }

        if (pairs.Count == 0) return resolvedBase;
        string sepChar = resolvedBase.Contains('?', StringComparison.Ordinal) ? "&" : "?";
        return resolvedBase + sepChar + string.Join("&", pairs);
    }

    public static string ResolveKeyValueLines(string? text, IEnumerable<ApiKeyValue> vars)
    {
        if (string.IsNullOrWhiteSpace(text)) return string.Empty;
        return ResolveVariables(text, vars);
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _httpClient.Dispose();
        _insecureHttpClient.Dispose();
    }
}
