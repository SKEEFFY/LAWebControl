using System.Globalization;

public sealed class GainControl
{
    private const double Min = -60.0, Max = 15.0;
    private readonly ILaTransport _net;
    private readonly int _channels;

    public GainControl(ILaTransport net, DeviceOptions o)
    {
        _net = net;
        _channels = o.Channels;
    }

    private string Path(int ch)
    {
        if (ch < 1 || ch > _channels)
            throw new ArgumentOutOfRangeException(nameof(ch), $"Канал 1..{_channels}");
        return $"control/dsp/output/{ch}/gain";
    }

    public async Task<double> GetAsync(int ch) =>
        double.Parse((await _net.GetAsync(Path(ch))).Trim(), CultureInfo.InvariantCulture);

    public Task SetAsync(int ch, double db)
    {
        if (db < Min || db > Max)
            throw new ArgumentOutOfRangeException(nameof(db), $"Gain: {Min}..{Max} dB");
        return _net.PostAsync(Path(ch), db.ToString("0.0", CultureInfo.InvariantCulture));
    }
}