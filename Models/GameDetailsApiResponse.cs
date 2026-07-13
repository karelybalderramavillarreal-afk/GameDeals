using System.Text.Json.Serialization;

namespace GameDeals.Models;

/// <summary>
/// Respuesta de CheapShark para games?id= (formato actual de la API).
/// </summary>
public class GameDetailsApiResponse
{
    [JsonPropertyName("info")]
    public GameDetailsInfo? Info { get; set; }

    [JsonPropertyName("deals")]
    public List<Deal> Deals { get; set; } = new();
}

public class GameDetailsInfo
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("steamAppID")]
    public string? SteamAppId { get; set; }

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = string.Empty;
}
