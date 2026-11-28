using System.Text.Json;

public sealed class LaDevice : IDisposable
{
    private readonly LaHttpTransport _transport;
    public MuteControl Mute { get; }
    public GainControl Gain { get; }

    public LaDevice(DeviceOptions o)
    {
        _transport = new LaHttpTransport(o);
        Mute = new MuteControl(_transport, o);
        Gain = new GainControl(_transport, o);
    }

    public Task<bool> GetMute(int ch) => Mute.GetAsync(ch);
    public Task SetMute(int ch, bool mute) => Mute.SetAsync(ch, mute);

    public Task<double> GetGain(int ch) => Gain.GetAsync(ch);
    public Task SetGain(int ch, double db) => Gain.SetAsync(ch, db);

    public void Dispose() => _transport.Dispose();

    

    public sealed record ChannelState(int Index, bool Mute, double Gain);

    public async Task<List<ChannelState>> GetAllAsync()
    {
        var json = await _transport.GetAsync("control/dsp/output");
        using var doc = JsonDocument.Parse(json);

        var list = new List<ChannelState>();
        foreach (var item in doc.RootElement.EnumerateArray())
            {
                list.Add(new ChannelState(
                    item.GetProperty("index").GetInt32(),
                    item.GetProperty("mute").GetBoolean(),
                    item.GetProperty("gain").GetDouble()));
            }
        return list;
    }
}