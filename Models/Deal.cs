using System.Text.Json.Serialization;

namespace GameDeals.Models;

/// <summary>
/// DTO de CheapShark. No se persiste en MySQL.
/// </summary>
public class Deal
{
    [JsonPropertyName("internalGameID")]
    public string InternalGameId { get; set; } = string.Empty;

    [JsonPropertyName("gameID")]
    public string GameId { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("salePrice")]
    public string SalePrice { get; set; } = string.Empty;

    [JsonPropertyName("price")]
    public string Price { get; set; } = string.Empty;

    [JsonPropertyName("normalPrice")]
    public string NormalPrice { get; set; } = string.Empty;

    [JsonPropertyName("retailPrice")]
    public string RetailPrice { get; set; } = string.Empty;

    [JsonPropertyName("savings")]
    public string Savings { get; set; } = string.Empty;

    [JsonPropertyName("storeID")]
    public string StoreId { get; set; } = string.Empty;

    [JsonPropertyName("dealID")]
    public string DealId { get; set; } = string.Empty;

    [JsonPropertyName("thumb")]
    public string Thumb { get; set; } = string.Empty;

    [JsonPropertyName("steamAppID")]
    public string? SteamAppId { get; set; }

    public string GetResolvedGameId() =>
        !string.IsNullOrWhiteSpace(GameId) ? GameId : InternalGameId;

    public string GetResolvedSalePrice() =>
        !string.IsNullOrWhiteSpace(SalePrice) ? SalePrice : Price;

    public string GetResolvedNormalPrice() =>
        !string.IsNullOrWhiteSpace(NormalPrice) ? NormalPrice : RetailPrice;
}
