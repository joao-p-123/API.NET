using ApiNet.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiNet.Data;

public class ApiDbContext(DbContextOptions<ApiDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(product => product.Id);
            entity.Property(product => product.Name)
                .HasMaxLength(150)
                .IsRequired();
            entity.Property(product => product.Description)
                .HasMaxLength(500);
            entity.Property(product => product.Price)
                .HasColumnType("decimal(18,2)");
            entity.Property(product => product.CreatedAtUtc)
                .HasDefaultValueSql("GETUTCDATE()");
        });
    }
}
