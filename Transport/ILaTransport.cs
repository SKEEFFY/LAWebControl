public interface ILaTransport
{
    Task<string> GetAsync(string path, CancellationToken ct = default);
    Task PostAsync(string path, string jsonBody, CancellationToken ct = default);
}