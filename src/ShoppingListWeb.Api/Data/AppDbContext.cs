using Microsoft.EntityFrameworkCore;
using ShoppingListWeb.Api.Models;

namespace ShoppingListWeb.Api.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Bu property → veritabanında "ShoppingItems" tablosuna karşılık gelir
    public DbSet<ShoppingItem> ShoppingItems => Set<ShoppingItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShoppingItem>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Unit)
                .HasMaxLength(50)
                .HasDefaultValue("adet");

            entity.Property(e => e.AddedAt)
                .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}
