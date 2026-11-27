public sealed class MuteControl
{
    private readonly ILaTransport _net;
    private readonly int _channels;

    public MuteControl(ILaTransport net, DeviceOptions o)
    {
        _net = net;
        _channels = o.Channels;
    }

    private string Path(int ch)
    {
        if (ch < 1 || ch > _channels)
            throw new ArgumentOutOfRangeException(nameof(ch), $"Канал 1..{_channels}");
        return $"control/dsp/output/{ch}/mute";
    }

    public async Task<bool> GetAsync(int ch) =>
        bool.Parse((await _net.GetAsync(Path(ch))).Trim());

    public Task SetAsync(int ch, bool mute) =>
        _net.PostAsync(Path(ch), mute ? "true" : "false");

    public async Task SetAllAsync(bool mute)
    {
        for (int ch = 1; ch <= _channels; ch++)
            await SetAsync(ch, mute);
    }
}