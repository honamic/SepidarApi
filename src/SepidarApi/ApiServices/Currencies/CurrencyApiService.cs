using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.ApiServices.Currencies.Dtos;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.Services.Currencies;

public class CurrencyApiService : ApiServiceBase
{
    const string CurrenciesPath = "/api/Currencies";

    private readonly SepidarConnection _connection;

    public CurrencyApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<ICollection<CurrencyResult>> GetCurrencies()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<ICollection<CurrencyResult>>(client, CurrenciesPath);
    }
}
