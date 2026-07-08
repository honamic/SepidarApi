namespace Honamic.SepidarApi.Tokens;

/// <summary>
/// Stores bearer tokens per connection so that multiple profiles do not share a token.
/// </summary>
public interface IBearerTokenStore
{
    Task<string?> GetAsync(string connectionKey, CancellationToken cancellationToken = default);

    Task SetAsync(string connectionKey, string token, CancellationToken cancellationToken = default);

    Task RemoveAsync(string connectionKey, CancellationToken cancellationToken = default);
}
