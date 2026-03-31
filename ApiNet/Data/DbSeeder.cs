using ApiNet.Models;

namespace ApiNet.Data;

public static class DbSeeder
{
    public static void Seed(ApiDbContext context)
    {
        if (context.Products.Any())
        {
            return;
        }

        context.Products.AddRange(
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Notebook Pro 14",
                Description = "Laptop for professional use.",
                Price = 6999.90m,
                Stock = 8,
                CreatedAtUtc = DateTime.UtcNow
            },
            new Product
            {
                Id = Guid.NewGuid(),
                Name = "Wireless Mouse",
                Description = "Ergonomic mouse with Bluetooth connection.",
                Price = 149.90m,
                Stock = 25,
                CreatedAtUtc = DateTime.UtcNow
            });

        context.SaveChanges();
    }
}
