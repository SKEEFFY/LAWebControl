public sealed record DeviceOptions(
    string Ip,
    string? User = "admin",
    string? Password = "rest",
    int Channels = 4,
    int MaxConcurrent = 4);