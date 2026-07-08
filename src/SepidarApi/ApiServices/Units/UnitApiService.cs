using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.ApiServices.Units.Dtos;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.Services.Items;

public class UnitApiService : ApiServiceBase
{
    const string UnitsPath = "/api/Units";

    private readonly SepidarConnection _connection;

    public UnitApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<ICollection<UnitResult>> GetUnits()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<ICollection<UnitResult>>(client, UnitsPath);
    }
}
