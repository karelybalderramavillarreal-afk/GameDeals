namespace GameDeals.ViewModels;

public class ProfileViewModel
{
    public int Id { get; set; }

    public string Nombre { get; set; } = string.Empty;

    public string Correo { get; set; } = string.Empty;

    public string FechaRegistro { get; set; } = string.Empty;

    public int DiasActivo { get; set; }

    public string? SuccessMessage { get; set; }

    public string? ErrorMessage { get; set; }
}
