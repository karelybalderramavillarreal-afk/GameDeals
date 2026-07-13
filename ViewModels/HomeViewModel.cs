namespace GameDeals.ViewModels;

public class HomeViewModel
{
    public List<DealCardViewModel> DealCards { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public bool HasDeals => DealCards.Count > 0;
}
