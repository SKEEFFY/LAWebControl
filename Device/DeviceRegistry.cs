public sealed class DeviceRegistry : IDisposable
{
    private readonly Dictionary<string, LaDevice> _devices;

    public DeviceRegistry(IEnumerable<DeviceOptions> options)
    {
        _devices = options.ToDictionary(o => o.Name, o => new LaDevice(o));
    }

    public LaDevice Get(string name) => 
        _devices.TryGetValue(name, out var d) 
            ? d 
            : throw new KeyNotFoundException($"усилитель '{name}' не найден");

    public IEnumerable<string> Names => _devices.Keys;

    public void Dispose()
    {
        foreach (var d in _devices.Values) d.Dispose();
    }
}