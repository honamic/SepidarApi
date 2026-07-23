namespace Honamic.SepidarApi.ApiServices.Currencies.Dtos;

public partial class CurrencyResult
{
    public override string ToString()
    {
        return $"{CurrencyID}-{Title}";
    }

    [System.Text.Json.Serialization.JsonPropertyName("CurrencyID")]
    public int CurrencyID { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("Title")]
    public string Title { get; set; } = default!;

    [System.Text.Json.Serialization.JsonPropertyName("IsMain")]
    public bool IsMain { get; set; }

    [System.Text.Json.Serialization.JsonPropertyName("PrecisionCount")]
    public int PrecisionCount { get; set; }
}