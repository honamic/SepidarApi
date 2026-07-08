using System.Collections.Concurrent;

namespace Honamic.SepidarApi.Tokens;

/// <summary>
/// In-memory <see cref="IBearerTokenStore"/> keyed by connection. Register as a singleton
/// so tokens are shared across clients that target the same profile.
/// </summary>
public sealed class InMemoryBearerTokenStore : IBearerTokenStore
{
    private readonly ConcurrentDictionary<string, string> _tokens = new();

    public Task<string?> GetAsync(string connectionKey, CancellationToken cancellationToken = default)
        => Task.FromResult(_tokens.TryGetValue(connectionKey, out var token) ? token : null);

    public Task SetAsync(string connectionKey, string token, CancellationToken cancellationToken = default)
    {
        _tokens[connectionKey] = token;
        return Task.CompletedTask;
    }

    public Task RemoveAsync(string connectionKey, CancellationToken cancellationToken = default)
    {
        _tokens.TryRemove(connectionKey, out _);
        return Task.CompletedTask;
    }
}
