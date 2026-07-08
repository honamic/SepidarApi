using Honamic.SepidarApi.Options;
using Honamic.SepidarApi.Tokens;

namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// اتصال به یک نمونه‌ی سپیدار (یک پروفایل): <see cref="SepidarApiOptions"/> را حمل می‌کند و
/// برای همان اتصال HttpClientِ پیکربندی‌شده می‌سازد. توکن هم per-connection نگهداری می‌شود.
///
/// برای هر پروفایل یک نمونه ساخته می‌شود؛ حالتِ تک‌اتصالِ قدیمی هم یک نمونه‌ی «پیش‌فرض»
/// از روی IOptions است (سازگاری عقب‌رو).
/// </summary>
public class SepidarHttpClientFactory
{
    public const string httpClientName = "SepidarApi";

    private readonly HttpMessageHandler _primaryHandler;
    private readonly IBearerTokensStore _tokens;

    public SepidarApiOptions Options { get; }

    /// <summary>کلیدِ یکتای این اتصال برای نگهداریِ توکن (تا پروفایل‌ها قاطی نشوند).</summary>
    public string ConnectionKey => $"{Options.BaseUrl}|{Options.RegistrationCode}|{Options.Username}";

    public SepidarHttpClientFactory(SepidarApiOptions options, HttpMessageHandler primaryHandler, IBearerTokensStore tokens)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
        _primaryHandler = primaryHandler ?? throw new ArgumentNullException(nameof(primaryHandler));
        _tokens = tokens ?? throw new ArgumentNullException(nameof(tokens));
    }

    public HttpClient CreateClient()
    {
        var interceptor = new HttpInterceptorService(this)
        {
            InnerHandler = _primaryHandler,
        };

        return new HttpClient(interceptor, disposeHandler: false)
        {
            BaseAddress = new Uri(Options.BaseUrl),
            Timeout = TimeSpan.FromSeconds(Options.Timeout),
        };
    }

    public Task<string?> GetTokenAsync() => _tokens.GetBearerTokenAsync(ConnectionKey);

    public Task StoreTokenAsync(string token) => _tokens.StoreToken(ConnectionKey, token);

    public Task RemoveTokenAsync() => _tokens.RemoveToken(ConnectionKey);
}
