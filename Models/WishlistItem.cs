namespace GameDeals.Models;

public class WishlistItem
{
    public int Id { get; set; }

    public int UsuarioId { get; set; }

    public string GameId { get; set; } = string.Empty;

    public string NombreJuego { get; set; } = string.Empty;

    public decimal Precio { get; set; }

    public string Store { get; set; } = string.Empty;

    public string Imagen { get; set; } = string.Empty;

    public DateTime FechaGuardado { get; set; }

    public Usuario Usuario { get; set; } = null!;
}
