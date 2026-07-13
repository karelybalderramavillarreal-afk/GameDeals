namespace GameDeals.ViewModels;

public class WishlistViewModel
{
    public List<WishlistItemViewModel> Items { get; set; } = new();

    public string? SuccessMessage { get; set; }

    public string? ErrorMessage { get; set; }

    public bool HasItems => Items.Count > 0;
}
