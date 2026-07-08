using Honamic.SepidarApi.Helper;
using Honamic.SepidarApi.Services.Users.Dtos;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// Handlerِ احراز هویت که به یک اتصالِ مشخص (<see cref="SepidarHttpClientFactory"/>) گره خورده است.
/// هدرها/AutoLogin/توکن را از همان اتصال می‌خواند تا چندپروفایلی درست کار کند.
/// </summary>
public class HttpInterceptorService : DelegatingHandler
{
    private readonly SepidarHttpClientFactory _connection;
    private const string loginPath = "/api/users/login";

    public HttpInterceptorService(SepidarHttpClientFactory connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        if (request == null)
        {
            throw new ArgumentNullException(nameof(request));
        }

        await AddAccessTokenToAllRequestsAsync(request);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            await _connection.RemoveTokenAsync();
        }

        return response;
    }

    private async Task AddAccessTokenToAllRequestsAsync(HttpRequestMessage request)
    {
        foreach (var item in CreateHeaders())
        {
            request.Headers.Add(item.Key, item.Value);
        }

        if (request.RequestUri?.AbsolutePath == loginPath)
        {
            return;
        }

        var token = await _connection.GetTokenAsync();

        if (token == null && _connection.Options.AutoLogin)
        {
            token = await Login(_connection.Options.Username, _connection.Options.Password);
        }

        request.Headers.Authorization =
            token is not null ? new AuthenticationHeaderValue("Bearer", token) : null;
    }

    public Dictionary<string, string> CreateHeaders()
    {
        var options = _connection.Options;

        if (options.PublicKey is null)
        {
            throw new Exception("SepidarApiOptions.PublicKey is not defined.");
        }

        if (options.IntegrationId is null)
        {
            throw new Exception("SepidarApiOptions.RegistrationCode is not defined.");
        }

        var guid = Guid.NewGuid();
        var headers = new Dictionary<string, string>
            {
                { "GenerationVersion", options.GenerationVersion },
                { "IntegrationID", options.IntegrationId },
                { "ArbitraryCode", guid.ToString() },
            };

        headers["EncArbitraryCode"] = CryptoHelper.RsaEncrypt(options.PublicKey, guid.ToByteArray());

        return headers;
    }

    public async Task<string> Login(string username, string password)
    {
        var data = new LoginRequest
        {
            UserName = username,
            PasswordHash = CryptoHelper.CreateMD5(password),
        };

        // مسیرِ login از افزودنِ توکن معاف است، پس این کلاینتِ تازه بازگشتی ایجاد نمی‌کند.
        using var client = _connection.CreateClient();

        var response = await client.PostAsJsonAsync(loginPath, data);

        if (response.IsSuccessStatusCode)
        {
            var jsonContent = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(jsonContent);
            if (!string.IsNullOrEmpty(loginResponse?.Token))
            {
                await _connection.StoreTokenAsync(loginResponse.Token);
                return loginResponse.Token;
            }
        }

        throw new Exception("login failed.");
    }
}
