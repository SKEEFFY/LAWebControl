using System.Globalization;
using System.Net;
using System.Text;

public sealed class Mute : IDisposable
{
    private readonly HttpClient _http;
    private readonly string _base;
    public int Channels { get; }

    // user = null -> без аутентификации (например LA7.16i, LA2Xi, P1)
    public Mute(string ip, string? user = "admin", string? pass = "rest", int channels = 4)
    {
        Channels = channels;
        _base = $"http://{ip}/api/control/dsp/output";

        var handler = new SocketsHttpHandler();
        if (user != null)
        {
            var cache = new CredentialCache();
            cache.Add(new Uri($"http://{ip}/"), "Digest", new NetworkCredential(user, pass));
            handler.Credentials = cache;
            handler.PreAuthenticate = true;
        }
        _http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(3) };
    }

    private void CheckChannel(int ch)
    {
        if (ch < 1 || ch > Channels)
            throw new ArgumentOutOfRangeException(nameof(ch), $"Канал 1..{Channels}");
    }

    private async Task PostAsync(string url, string body)
    {
        using var content = new StringContent(body, Encoding.UTF8, "application/json");
        using var resp = await _http.PostAsync(url, content);
        if (resp.StatusCode == HttpStatusCode.Forbidden)
            throw new UnauthorizedAccessException("403: неверный логин/пароль или не передана аутентификация");
        resp.EnsureSuccessStatusCode();
    }

    // ---- MUTE ----
    public async Task<bool> GetMuteAsync(int ch)
    {
        CheckChannel(ch);
        var s = await _http.GetStringAsync($"{_base}/{ch}/mute");
        return bool.Parse(s.Trim());
    }

    public Task SetMuteAsync(int ch, bool mute)
    {
        CheckChannel(ch);
        return PostAsync($"{_base}/{ch}/mute", mute ? "true" : "false");
    }

    public async Task SetMuteAllAsync(bool mute)
    {
        for (int ch = 1; ch <= Channels; ch++)
            await SetMuteAsync(ch, mute);
    }

    // ---- GAIN (-60.0 .. +15.0 dB) ----
    public async Task<double> GetGainAsync(int ch)
    {
        CheckChannel(ch);
        var s = await _http.GetStringAsync($"{_base}/{ch}/gain");
        return double.Parse(s.Trim(), CultureInfo.InvariantCulture);
    }

    public Task SetGainAsync(int ch, double db)
    {
        CheckChannel(ch);
        if (db < -60.0 || db > 15.0)
            throw new ArgumentOutOfRangeException(nameof(db), "Gain: -60.0..15.0 dB");
        return PostAsync($"{_base}/{ch}/gain", db.ToString("0.0", CultureInfo.InvariantCulture));
    }

    public void Dispose() => _http.Dispose();
}