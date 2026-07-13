using System.Text.Json.Serialization;

namespace GameDeals.Models;

/// <summary>
/// DTO de CheapShark. No se persiste en MySQL.
/// </summary>
public class Store
{
    [JsonPropertyName("storeID")]
    public string StoreId { get; set; } = string.Empty;

    [JsonPropertyName("storeName")]
    public string StoreName { get; set; } = string.Empty;

    [JsonPropertyName("isActive")]
    public int IsActive { get; set; }
}
