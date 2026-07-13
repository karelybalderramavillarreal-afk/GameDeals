using System.ComponentModel.DataAnnotations;

namespace GameDeals.ViewModels;

public class EditProfileViewModel : IValidatableObject
{
    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(100, ErrorMessage = "El nombre no puede exceder 100 caracteres.")]
    [Display(Name = "Nombre")]
    public string Nombre { get; set; } = string.Empty;

    [Display(Name = "Correo")]
    public string Correo { get; set; } = string.Empty;

    [StringLength(100, ErrorMessage = "La contraseña no puede exceder 100 caracteres.")]
    [DataType(DataType.Password)]
    [Display(Name = "Nueva contraseña")]
    public string? NewPassword { get; set; }

    [DataType(DataType.Password)]
    [Display(Name = "Confirmar contraseña")]
    public string? ConfirmPassword { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (!string.IsNullOrWhiteSpace(NewPassword))
        {
            if (NewPassword.Length < 6)
            {
                yield return new ValidationResult(
                    "La contraseña debe tener al menos 6 caracteres.",
                    new[] { nameof(NewPassword) });
            }

            if (NewPassword != ConfirmPassword)
            {
                yield return new ValidationResult(
                    "Las contraseñas no coinciden.",
                    new[] { nameof(ConfirmPassword) });
            }
        }
    }
}
