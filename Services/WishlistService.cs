using GameDeals.Models;
using GameDeals.Repositories;
using GameDeals.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace GameDeals.Services;

public class WishlistService
{
    private readonly WishlistRepository _wishlistRepository;

    public WishlistService(WishlistRepository wishlistRepository)
    {
        _wishlistRepository = wishlistRepository;
    }

    public async Task<WishlistViewModel> GetUserWishlistAsync(int userId)
    {
        var items = await _wishlistRepository.GetByUserIdAsync(userId);

        return new WishlistViewModel
        {
            Items = items.Select(MapToViewModel).ToList()
        };
    }

    public async Task<(bool Success, string Message)> AddGameAsync(int userId, AddToWishlistViewModel? model)
    {
        if (model is null)
        {
            return (false, "No se recibieron datos del juego.");
        }

        if (string.IsNullOrWhiteSpace(model.GameId))
        {
            return (false, "No se pudo identificar el juego.");
        }

        if (string.IsNullOrWhiteSpace(model.NombreJuego))
        {
            return (false, "El nombre del juego es obligatorio.");
        }

        if (string.IsNullOrWhiteSpace(model.Precio) || !TryParsePrice(model.Precio, out var precio))
        {
            return (false, "El precio del juego no es válido.");
        }

        if (string.IsNullOrWhiteSpace(model.Store))
        {
            return (false, "La tienda del juego es obligatoria.");
        }

        if (await _wishlistRepository.ExistsAsync(userId, model.GameId))
        {
            return (false, "Este juego ya está en tu wishlist.");
        }

        var item = new WishlistItem
        {
            UsuarioId = userId,
            GameId = model.GameId.Trim(),
            NombreJuego = model.NombreJuego.Trim(),
            Precio = precio,
            Store = model.Store.Trim(),
            Imagen = model.Imagen?.Trim() ?? string.Empty,
            FechaGuardado = DateTime.UtcNow
        };

        try
        {
            await _wishlistRepository.AddAsync(item);
            return (true, "Juego agregado a tu wishlist.");
        }
        catch (DbUpdateException)
        {
            return (false, "Este juego ya está en tu wishlist.");
        }
    }

    public async Task<(bool Success, string? ErrorMessage)> RemoveGameAsync(int userId, int itemId)
    {
        var item = await _wishlistRepository.GetByIdAsync(itemId);

        if (item is null || item.UsuarioId != userId)
        {
            return (false, "No se encontró el juego en tu wishlist.");
        }

        await _wishlistRepository.RemoveAsync(item);
        return (true, null);
    }

    private static WishlistItemViewModel MapToViewModel(WishlistItem item)
    {
        return new WishlistItemViewModel
        {
            Id = item.Id,
            GameId = item.GameId,
            NombreJuego = item.NombreJuego,
            Precio = $"${item.Precio:F2}",
            Store = item.Store,
            Imagen = item.Imagen,
            FechaGuardado = item.FechaGuardado.ToLocalTime().ToString("dd/MM/yyyy")
        };
    }

    private static bool TryParsePrice(string? price, out decimal value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(price))
        {
            return false;
        }

        var cleaned = price.Replace("$", string.Empty).Trim();

        return decimal.TryParse(cleaned, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out value);
    }
}
