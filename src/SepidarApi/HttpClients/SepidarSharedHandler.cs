namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// یک <see cref="SocketsHttpHandler"/> مشترک برای همه‌ی اتصال‌ها تا سوکت‌ها pool شوند.
/// هر اتصال (پروفایل) یک HttpClient سبک روی همین handler می‌سازد؛ خودِ handler dispose نمی‌شود.
/// </summary>
public sealed class SepidarSharedHandler : IDisposable
{
    public SocketsHttpHandler Handler { get; } = new SocketsHttpHandler
    {
        PooledConnectionLifetime = TimeSpan.FromMinutes(5),
    };

    public void Dispose() => Handler.Dispose();
}
