using System.Security.Claims;
using GameDeals.Models;
using GameDeals.Repositories;
using GameDeals.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

namespace GameDeals.Services;

public class AuthenticationService
{
    private readonly UserRepository _userRepository;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly PasswordHasher<Usuario> _passwordHasher;

    public AuthenticationService(
        UserRepository userRepository,
        IHttpContextAccessor httpContextAccessor)
    {
        _userRepository = userRepository;
        _httpContextAccessor = httpContextAccessor;
        _passwordHasher = new PasswordHasher<Usuario>();
    }

    public int? GetCurrentUserId()
    {
        var userIdClaim = _httpContextAccessor.HttpContext?.User
            .FindFirst(ClaimTypes.NameIdentifier)?.Value;

        if (int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }

        return null;
    }

    public async Task<(bool Success, string? ErrorMessage)> LoginAsync(LoginViewModel model)
    {
        var correo = model.Correo.Trim().ToLowerInvariant();
        var usuario = await ValidateCredentialsAsync(correo, model.Password);

        if (usuario is null)
        {
            return (false, "Correo o contraseña incorrectos.");
        }

        await SignInAsync(usuario);
        return (true, null);
    }

    public async Task<Usuario?> ValidateCredentialsAsync(string email, string password)
    {
        var usuario = await _userRepository.GetByEmailAsync(email);

        if (usuario is null)
        {
            return null;
        }

        var result = _passwordHasher.VerifyHashedPassword(
            usuario, usuario.PasswordHash, password);

        return result == PasswordVerificationResult.Success
            ? usuario
            : null;
    }

    public string HashPassword(Usuario usuario, string password)
    {
        return _passwordHasher.HashPassword(usuario, password);
    }

    public async Task SignInAsync(Usuario usuario)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nombre)
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await _httpContextAccessor.HttpContext!.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal);
    }

    public async Task SignOutAsync()
    {
        await _httpContextAccessor.HttpContext!.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
