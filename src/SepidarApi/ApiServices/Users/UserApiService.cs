using Honamic.SepidarApi.ApiServices;
using Honamic.SepidarApi.Helper;
using Honamic.SepidarApi.HttpClients;
using Honamic.SepidarApi.Services.Users.Dtos;

namespace Honamic.SepidarApi.Services.Users;

public class UserApiService : ApiServiceBase
{
    const string LoginPath = "/api/users/login";

    private readonly SepidarConnection _connection;

    public UserApiService(SepidarConnection connection)
    {
        _connection = connection;
    }

    public async Task<LoginResponse> Login(string username, string password)
    {
        var data = new LoginRequest
        {
            UserName = username,
            PasswordHash = CryptoHelper.CreateMD5(password),
        };

        using var client = _connection.CreateClient();

        var loginResponse = await PostAsync<LoginRequest, LoginResponse>(client, LoginPath, data);

        await _connection.SetTokenAsync(loginResponse.Token);

        return loginResponse;
    }
}
