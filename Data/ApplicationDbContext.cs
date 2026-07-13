using GameDeals.Models;
using Microsoft.EntityFrameworkCore;

namespace GameDeals.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();

    public DbSet<WishlistItem> Wishlist => Set<WishlistItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");

            entity.HasKey(u => u.Id);

            entity.Property(u => u.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(u => u.Correo)
                .IsRequired()
                .HasMaxLength(150);

            entity.HasIndex(u => u.Correo)
                .IsUnique();

            entity.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(255);

            entity.Property(u => u.FechaRegistro)
                .IsRequired();
        });

        modelBuilder.Entity<WishlistItem>(entity =>
        {
            entity.ToTable("Wishlist");

            entity.HasKey(w => w.Id);

            entity.Property(w => w.GameId)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(w => w.GameId);

            entity.Property(w => w.NombreJuego)
                .HasMaxLength(255);

            entity.Property(w => w.Precio)
                .HasPrecision(10, 2);

            entity.Property(w => w.Store)
                .HasMaxLength(100);

            entity.Property(w => w.Imagen)
                .HasMaxLength(500);

            entity.Property(w => w.FechaGuardado)
                .IsRequired();

            entity.HasIndex(w => w.UsuarioId);

            entity.HasIndex(w => new { w.UsuarioId, w.GameId })
                .IsUnique();

            entity.HasOne(w => w.Usuario)
                .WithMany(u => u.WishlistItems)
                .HasForeignKey(w => w.UsuarioId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
