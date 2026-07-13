using System.ComponentModel.DataAnnotations;

namespace GameDeals.ViewModels;

public class AddToWishlistViewModel
{
    [Required]
    public string GameId { get; set; } = string.Empty;

    [Required]
    public string NombreJuego { get; set; } = string.Empty;

    [Required]
    public string Precio { get; set; } = string.Empty;

    [Required]
    public string Store { get; set; } = string.Empty;

    public string Imagen { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }
}
