using ApiNet.Models;
using ApiNet.Data;
using Microsoft.EntityFrameworkCore;

namespace ApiNet.Repositories;

public class ProductRepository(ApiDbContext context) : IProductRepository
{
    public IReadOnlyList<Product> GetAll()
    {
        return context.Products
            .AsNoTracking()
            .OrderBy(product => product.Name)
            .ToList();
    }

    public Product? GetById(Guid id)
    {
        return context.Products.FirstOrDefault(product => product.Id == id);
    }

    public Product Add(Product product)
    {
        context.Products.Add(product);
        context.SaveChanges();
        return product;
    }

    public Product Update(Product product)
    {
        context.Products.Update(product);
        context.SaveChanges();
        return product;
    }

    public bool Delete(Guid id)
    {
        var product = GetById(id);
        if (product is null)
        {
            return false;
        }

        context.Products.Remove(product);
        context.SaveChanges();
        return true;
    }
}
