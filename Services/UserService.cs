using GameDeals.Models;
using GameDeals.Repositories;
using GameDeals.ViewModels;

namespace GameDeals.Services;

public class UserService
{
    private readonly UserRepository _userRepository;
    private readonly AuthenticationService _authenticationService;

    public UserService(
        UserRepository userRepository,
        AuthenticationService authenticationService)
    {
        _userRepository = userRepository;
        _authenticationService = authenticationService;
    }

    public Task<Usuario?> GetByIdAsync(int id)
    {
        return _userRepository.GetByIdAsync(id);
    }

    public Task<Usuario?> GetByEmailAsync(string email)
    {
        return _userRepository.GetByEmailAsync(email);
    }

    public Task<bool> EmailExistsAsync(string email)
    {
        return _userRepository.EmailExistsAsync(email);
    }

    public async Task<ProfileViewModel?> GetProfileAsync(int userId)
    {
        var usuario = await _userRepository.GetByIdAsync(userId);

        if (usuario is null)
        {
            return null;
        }

        return MapToProfileViewModel(usuario);
    }

    public async Task<EditProfileViewModel?> GetEditProfileAsync(int userId)
    {
        var usuario = await _userRepository.GetByIdAsync(userId);

        if (usuario is null)
        {
            return null;
        }

        return new EditProfileViewModel
        {
            Nombre = usuario.Nombre,
            Correo = usuario.Correo
        };
    }

    public async Task<(bool Success, string? ErrorMessage, Usuario? User)> UpdateProfileAsync(
        int userId, EditProfileViewModel model)
    {
        var usuario = await _userRepository.GetByIdAsync(userId);

        if (usuario is null || usuario.Id != userId)
        {
            return (false, "No se encontró el usuario.", null);
        }

        usuario.Nombre = model.Nombre.Trim();

        if (!string.IsNullOrWhiteSpace(model.NewPassword))
        {
            usuario.PasswordHash = _authenticationService.HashPassword(usuario, model.NewPassword);
        }

        await _userRepository.UpdateAsync(usuario);

        return (true, null, usuario);
    }

    public async Task<(bool Success, string? ErrorMessage, Usuario? User)> RegisterAsync(RegisterViewModel model)
    {
        var correo = model.Correo.Trim().ToLowerInvariant();

        if (await _userRepository.EmailExistsAsync(correo))
        {
            return (false, "El correo ya está registrado.", null);
        }

        var usuario = new Usuario
        {
            Nombre = model.Nombre.Trim(),
            Correo = correo,
            FechaRegistro = DateTime.UtcNow
        };

        usuario.PasswordHash = _authenticationService.HashPassword(usuario, model.Password);

        var createdUser = await _userRepository.CreateAsync(usuario);

        return (true, null, createdUser);
    }

    private static ProfileViewModel MapToProfileViewModel(Usuario usuario)
    {
        var fechaLocal = usuario.FechaRegistro.ToLocalTime();

        return new ProfileViewModel
        {
            Id = usuario.Id,
            Nombre = usuario.Nombre,
            Correo = usuario.Correo,
            FechaRegistro = fechaLocal.ToString("dd/MM/yyyy"),
            DiasActivo = Math.Max(1, (DateTime.Now - fechaLocal).Days + 1)
        };
    }
}
