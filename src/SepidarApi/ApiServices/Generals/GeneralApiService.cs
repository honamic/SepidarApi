using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.ApiServices.Units.Dtos;
using Honamic.SepidarApi.HttpClients;

namespace Honamic.SepidarApi.Services.Items;

public class GeneralApiService : ApiServiceBase
{
    const string GenerationVersionPath = "/api/General/GenerationVersion";
    const string SettingsPath = "/api/General/Settings";

    private readonly SepidarConnection _connection;

    public GeneralApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<GeneralResult> GetGenerationVersion()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<GeneralResult>(client, GenerationVersionPath);
    }

    public async Task<SettingsResut> GetSettings()
    {
        using var client = _connection.CreateClient();

        return await GetAsync<SettingsResut>(client, SettingsPath);
    }
}
