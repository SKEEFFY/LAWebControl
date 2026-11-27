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

    public void Dispose() => _transport.Dispose();
}