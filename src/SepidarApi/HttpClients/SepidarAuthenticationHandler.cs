using Honamic.SepidarApi.Helper;
using Honamic.SepidarApi.Services.Users.Dtos;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace Honamic.SepidarApi.HttpClients;

/// <summary>
/// A <see cref="DelegatingHandler"/> bound to a single <see cref="SepidarConnection"/>. It
/// adds the required Sepidar headers, performs auto-login when needed, and attaches the
/// bearer token for that profile.
/// </summary>
public sealed class SepidarAuthenticationHandler : DelegatingHandler
{
    private const string LoginPath = "/api/users/login";

    private readonly SepidarConnection _connection;

    public SepidarAuthenticationHandler(SepidarConnection connection)
    {
        _connection = connection ?? throw new ArgumentNullException(nameof(connection));
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);

        await AuthorizeRequestAsync(request);

        var response = await base.SendAsync(request, cancellationToken);

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await _connection.ClearTokenAsync();
        }

        return response;
    }

    private async Task AuthorizeRequestAsync(HttpRequestMessage request)
    {
        foreach (var header in CreateHeaders())
        {
            request.Headers.Add(header.Key, header.Value);
        }

        if (request.RequestUri?.AbsolutePath == LoginPath)
        {
            return;
        }

        var token = await _connection.GetTokenAsync();

        if (token is null && _connection.Options.AutoLogin)
        {
            token = await LoginAsync();
        }

        request.Headers.Authorization = token is not null
            ? new AuthenticationHeaderValue("Bearer", token)
            : null;
    }

    private Dictionary<string, string> CreateHeaders()
    {
        var options = _connection.Options;

        if (options.PublicKey is null)
        {
            throw new InvalidOperationException("SepidarApiOptions.PublicKey is not defined.");
        }

        if (options.IntegrationId is null)
        {
            throw new InvalidOperationException("SepidarApiOptions.RegistrationCode is not defined.");
        }

        var arbitraryCode = Guid.NewGuid();

        return new Dictionary<string, string>
        {
            ["GenerationVersion"] = options.GenerationVersion,
            ["IntegrationID"] = options.IntegrationId,
            ["ArbitraryCode"] = arbitraryCode.ToString(),
            ["EncArbitraryCode"] = CryptoHelper.RsaEncrypt(options.PublicKey, arbitraryCode.ToByteArray()),
        };
    }

    private async Task<string> LoginAsync()
    {
        var data = new LoginRequest
        {
            UserName = _connection.Options.Username,
            PasswordHash = CryptoHelper.CreateMD5(_connection.Options.Password),
        };

        // The login path is exempt from token handling, so this client does not recurse.
        using var client = _connection.CreateClient();

        var response = await client.PostAsJsonAsync(LoginPath, data);

        if (response.IsSuccessStatusCode)
        {
            var json = await response.Content.ReadAsStringAsync();
            var loginResponse = JsonSerializer.Deserialize<LoginResponse>(json);

            if (!string.IsNullOrEmpty(loginResponse?.Token))
            {
                await _connection.SetTokenAsync(loginResponse.Token);
                return loginResponse.Token;
            }
        }

        throw new InvalidOperationException("Sepidar login failed.");
    }
}
