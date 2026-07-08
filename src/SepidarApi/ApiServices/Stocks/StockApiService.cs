using Honamic.SepidarApi.ApiServices.Stocks.Dtos;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.ApiServices.Stocks;

public class StockApiService : ApiServiceBase
{
    const string StocksPath = "/api/Stocks";

    private readonly SepidarConnection _connection;

    public StockApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<ICollection<StockResult>> GetStocks()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<ICollection<StockResult>>(client, StocksPath);
    }
}
