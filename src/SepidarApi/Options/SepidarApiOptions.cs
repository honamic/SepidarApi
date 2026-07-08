namespace Honamic.SepidarApi.Options;

/// <summary>
/// Connection settings for a single Sepidar instance (one profile).
/// </summary>
public class SepidarApiOptions
{
    public string GenerationVersion { get; set; } = "110";

    public string RegistrationCode { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;

    public string? PublicKey { get; set; }

    public string BaseUrl { get; set; } = string.Empty;

    /// <summary>Request timeout in seconds.</summary>
    public int Timeout { get; set; } = 20;

    public bool AutoLogin { get; set; } = true;

    /// <summary>The IntegrationID sent to Sepidar: the first four characters of the registration code.</summary>
    public string? IntegrationId =>
        RegistrationCode is { Length: >= 4 } ? RegistrationCode[..4] : null;
}
