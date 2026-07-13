namespace GameDeals.ViewModels;

public class DealCardViewModel
{
    public string DealId { get; set; } = string.Empty;

    public string GameId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string StoreName { get; set; } = string.Empty;

    public string SalePrice { get; set; } = string.Empty;

    public string NormalPrice { get; set; } = string.Empty;

    public string Savings { get; set; } = string.Empty;

    public string Thumb { get; set; } = string.Empty;

    public string? SteamAppId { get; set; }

    public string RawSalePrice { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public string DealRedirectUrl { get; set; } = string.Empty;

    public bool HasDealLink => !string.IsNullOrWhiteSpace(DealId);

    public bool HasGameLink => !string.IsNullOrWhiteSpace(GameId);

    public bool CanAddToWishlist =>
        HasGameLink &&
        !string.IsNullOrWhiteSpace(Title) &&
        !string.IsNullOrWhiteSpace(RawSalePrice) &&
        !string.IsNullOrWhiteSpace(StoreName);
}
