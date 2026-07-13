namespace GameDeals.ViewModels;

public class WishlistItemViewModel
{
    public int Id { get; set; }

    public string GameId { get; set; } = string.Empty;

    public string NombreJuego { get; set; } = string.Empty;

    public string Precio { get; set; } = string.Empty;

    public string Store { get; set; } = string.Empty;

    public string Imagen { get; set; } = string.Empty;

    public string FechaGuardado { get; set; } = string.Empty;
}
