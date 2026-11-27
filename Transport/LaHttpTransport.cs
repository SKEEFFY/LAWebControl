using System.Net;
using System.Text;

public sealed class LaHttpTransport : ILaTransport, IDisposable
{
    private readonly HttpClient _http;
    private readonly SemaphoreSlim _gate;
    private readonly string _root;

    public LaHttpTransport(DeviceOptions o)
    {
        _root = $"http://{o.Ip}/api/";
        _gate = new SemaphoreSlim(o.MaxConcurrent, o.MaxConcurrent);

        var handler = new SocketsHttpHandler { MaxConnectionsPerServer = o.MaxConcurrent };
        if (o.User != null)
        {
            var cache = new CredentialCache();
            cache.Add(new Uri($"http://{o.Ip}/"), "Digest", new NetworkCredential(o.User, o.Password));
            handler.Credentials = cache;
            handler.PreAuthenticate = true;
        }
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };
    }

    public async Task<string> GetAsync(string path, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            using var resp = await _http.GetAsync(_root + path, ct);
            Check(resp);
            return await resp.Content.ReadAsStringAsync(ct);
        }
        finally { _gate.Release(); }
    }

    public async Task PostAsync(string path, string jsonBody, CancellationToken ct = default)
    {
        await _gate.WaitAsync(ct);
        try
        {
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");
            using var resp = await _http.PostAsync(_root + path, content, ct);
            Check(resp);
        }
        finally { _gate.Release(); }
    }

    private static void Check(HttpResponseMessage resp)
    {
        if (resp.StatusCode == HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("403: неверный логин/пароль или не передана аутентификация");
        resp.EnsureSuccessStatusCode();
    }

    public void Dispose() { _http.Dispose(); _gate.Dispose(); }
}