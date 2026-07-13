namespace GameDeals.ViewModels;

public class GameDetailsViewModel
{
    public string GameId { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public string CheapestPrice { get; set; } = string.Empty;

    public string RawCheapestPrice { get; set; } = string.Empty;

    public string CheapestStoreName { get; set; } = string.Empty;

    public List<GameDealViewModel> Deals { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public bool IsFound => string.IsNullOrEmpty(ErrorMessage) && !string.IsNullOrEmpty(GameId);

    public bool HasDeals => Deals.Count > 0;
}

public class GameDealViewModel
{
    public string StoreName { get; set; } = string.Empty;

    public string NormalPrice { get; set; } = string.Empty;

    public string SalePrice { get; set; } = string.Empty;

    public string Savings { get; set; } = string.Empty;

    public string DealRedirectUrl { get; set; } = string.Empty;
}
