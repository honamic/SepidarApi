using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.ApiServices.SaleTypes.Dtos;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.Services.Items;

public class SaleTypeApiService : ApiServiceBase
{
    const string SaleTypesPath = "/api/SaleTypes";

    private readonly SepidarConnection _connection;

    public SaleTypeApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<ICollection<SaleTypeResult>> GetSaleTypes()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<ICollection<SaleTypeResult>>(client, SaleTypesPath);
    }
}
