namespace Honamic.SepidarApi.Tokens;

public interface IBearerTokensStore
{
    Task<string?> GetBearerTokenAsync(string connectionKey);
    Task StoreToken(string connectionKey, string token);
    Task RemoveToken(string connectionKey);
}
