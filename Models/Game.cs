using System.Text.Json.Serialization;

namespace GameDeals.Models;

/// <summary>
/// DTO de CheapShark. No se persiste en MySQL.
/// </summary>
public class Game
{
    [JsonPropertyName("gameID")]
    public string GameId { get; set; } = string.Empty;

    [JsonPropertyName("steamAppID")]
    public string? SteamAppId { get; set; }

    [JsonPropertyName("cheapest")]
    public string? Cheapest { get; set; }

    [JsonPropertyName("cheapestDealID")]
    public string? CheapestDealId { get; set; }

    [JsonPropertyName("external")]
    public string External { get; set; } = string.Empty;

    [JsonPropertyName("internalName")]
    public string InternalName { get; set; } = string.Empty;

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = string.Empty;

    [JsonPropertyName("deals")]
    public List<Deal> Deals { get; set; } = new();
}
