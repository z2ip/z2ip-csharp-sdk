using System.Net.Http.Json;
using System.Text.Json;

namespace Z2ip;

public sealed class ApiError(int status, string body) : Exception($"Z2IP API returned HTTP {status}")
{
    public int Status { get; } = status;
    public string Body { get; } = body;
}

public sealed class Z2ipClient : IDisposable
{
    private readonly string apiKey;
    private readonly string baseUrl;
    private readonly HttpClient http;
    private readonly bool ownsHttp;
    public Z2ipClient(string apiKey, string baseUrl = "https://z2ip.com/api/v1", HttpClient? httpClient = null)
    {
        this.apiKey = apiKey;
        this.baseUrl = baseUrl.TrimEnd('/');
        ownsHttp = httpClient is null;
        http = httpClient ?? new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
    }

    private async Task<JsonElement> RequestAsync(string method, string path, object? body, CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), baseUrl + path);
        request.Headers.Add("X-API-Key", apiKey);
        request.Headers.Accept.ParseAdd("application/json");
        if (body is not null) request.Content = JsonContent.Create(body);
        using var response = await http.SendAsync(request, cancellationToken).ConfigureAwait(false);
        var text = await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false);
        if (!response.IsSuccessStatusCode) throw new ApiError((int)response.StatusCode, text);
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    public void Dispose() { if (ownsHttp) http.Dispose(); }

    public Task<JsonElement> ListIpRulesAsync(CancellationToken cancellationToken = default) =>
        RequestAsync("GET", "/resources/dynamic/ip-lists", null, cancellationToken);

    public Task<JsonElement> AddIpRulesAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("POST", "/resources/dynamic/ip-lists/add", body, cancellationToken);

    public Task<JsonElement> DeleteIpRulesAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("POST", "/resources/dynamic/ip-lists/delete", body, cancellationToken);

    public Task<JsonElement> ListBlockedDomainsAsync(CancellationToken cancellationToken = default) =>
        RequestAsync("GET", "/resources/dynamic/blocked-domains", null, cancellationToken);

    public Task<JsonElement> AddBlockedDomainAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("POST", "/resources/dynamic/blocked-domains/add", body, cancellationToken);

    public Task<JsonElement> DeleteBlockedDomainAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("POST", "/resources/dynamic/blocked-domains/delete", body, cancellationToken);

    public Task<JsonElement> UpdateIpRemarkAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("PATCH", "/resources/dynamic/ip-lists/remark", body, cancellationToken);

    public Task<JsonElement> UpdateDomainRemarkAsync(object body, CancellationToken cancellationToken = default) =>
        RequestAsync("PATCH", "/resources/dynamic/blocked-domains/remark", body, cancellationToken);
}
