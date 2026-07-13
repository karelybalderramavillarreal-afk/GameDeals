using GameDeals.Data;
using GameDeals.Models;
using Microsoft.EntityFrameworkCore;

namespace GameDeals.Repositories;

public class WishlistRepository
{
    private readonly ApplicationDbContext _context;

    public WishlistRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<WishlistItem>> GetByUserIdAsync(int userId)
    {
        return await _context.Wishlist
            .Where(w => w.UsuarioId == userId)
            .OrderByDescending(w => w.FechaGuardado)
            .ToListAsync();
    }

    public async Task<WishlistItem?> GetByIdAsync(int id)
    {
        return await _context.Wishlist.FindAsync(id);
    }

    public async Task<bool> ExistsAsync(int userId, string gameId)
    {
        return await _context.Wishlist
            .AnyAsync(w => w.UsuarioId == userId && w.GameId == gameId);
    }

    public async Task<WishlistItem> AddAsync(WishlistItem item)
    {
        _context.Wishlist.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task RemoveAsync(WishlistItem item)
    {
        _context.Wishlist.Remove(item);
        await _context.SaveChangesAsync();
    }
}
