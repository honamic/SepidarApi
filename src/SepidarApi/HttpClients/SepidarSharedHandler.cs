namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// A single pooled <see cref="SocketsHttpHandler"/> shared by every connection. Each
/// connection builds a lightweight <see cref="HttpClient"/> on top of it, so sockets are
/// reused across profiles. Registered as a singleton; the handler itself is never disposed
/// by the per-request clients.
/// </summary>
public sealed class SepidarSharedHandler : IDisposable
{
    public SocketsHttpHandler Handler { get; } = new()
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    };

    public void Dispose() => Handler.Dispose();
}
