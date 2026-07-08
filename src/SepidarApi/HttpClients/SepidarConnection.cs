using Honamic.SepidarApi.Options;
using Honamic.SepidarApi.Tokens;

namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// Represents a connection to a single Sepidar instance (one profile). It carries the
/// <see cref="SepidarApiOptions"/>, creates configured <see cref="HttpClient"/> instances,
/// and owns the token slot for the profile.
/// </summary>
public sealed class SepidarConnection
{
    private readonly HttpMessageHandler _primaryHandler;
    private readonly IBearerTokenStore _tokenStore;

    public SepidarApiOptions Options { get; }

    /// <summary>Unique key used to isolate the bearer token per profile.</summary>
    public string Key => $"{Options.BaseUrl}|{Options.RegistrationCode}|{Options.Username}";

    public SepidarConnection(SepidarApiOptions options, HttpMessageHandler primaryHandler, IBearerTokenStore tokenStore)
    {
        Options = options ?? throw new ArgumentNullException(nameof(options));
        _primaryHandler = primaryHandler ?? throw new ArgumentNullException(nameof(primaryHandler));
        _tokenStore = tokenStore ?? throw new ArgumentNullException(nameof(tokenStore));
    }

    public HttpClient CreateClient()
    {
        var authHandler = new SepidarAuthenticationHandler(this)
        {
            InnerHandler = _primaryHandler,
        };

        return new HttpClient(authHandler, disposeHandler: false)
        {
            BaseAddress = new Uri(Options.BaseUrl),
            Timeout = TimeSpan.FromSeconds(Options.Timeout),
        };
    }

    public Task<string?> GetTokenAsync() => _tokenStore.GetAsync(Key);

    public Task SetTokenAsync(string token) => _tokenStore.SetAsync(Key, token);

    public Task ClearTokenAsync() => _tokenStore.RemoveAsync(Key);
}
