using System.Collections.Concurrent;

namespace Honamic.SepidarApi.Tokens;

/// <summary>
/// نگهدارنده‌ی توکن per-connection. کلید، هویتِ یک اتصال/پروفایل است تا توکنِ
/// پروفایل‌های مختلف روی هم نیفتند (پشتیبانی چندپروفایلی).
/// </summary>
public class InMemoryBearerTokensStore : IBearerTokensStore
{
    private static readonly ConcurrentDictionary<string, string> Tokens = new();

    public Task<string?> GetBearerTokenAsync(string connectionKey)
    {
        return Task.FromResult(Tokens.TryGetValue(connectionKey, out var token) ? token : null);
    }

    public Task StoreToken(string connectionKey, string token)
    {
        Tokens[connectionKey] = token;
        return Task.CompletedTask;
    }

    public Task RemoveToken(string connectionKey)
    {
        Tokens.TryRemove(connectionKey, out _);
        return Task.CompletedTask;
    }
}
