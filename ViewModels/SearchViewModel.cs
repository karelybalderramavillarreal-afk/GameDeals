namespace GameDeals.ViewModels;

public class SearchViewModel
{
    public string Title { get; set; } = string.Empty;

    public List<DealCardViewModel> Results { get; set; } = new();

    public string? ErrorMessage { get; set; }

    public bool HasSearched => !string.IsNullOrWhiteSpace(Title);

    public bool HasResults => Results.Count > 0;
}
