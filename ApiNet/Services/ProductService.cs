using ApiNet.DTOs;
using ApiNet.Models;
using ApiNet.Repositories;

namespace ApiNet.Services;

public class ProductService(IProductRepository productRepository)
{
    public IReadOnlyList<Product> GetAll()
    {
        return productRepository.GetAll();
    }

    public Product? GetById(Guid id)
    {
        return productRepository.GetById(id);
    }

    public Product Create(CreateProductRequest request)
    {
        var product = new Product
        {
            Id = Guid.NewGuid(),
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            Price = request.Price,
            Stock = request.Stock,
            CreatedAtUtc = DateTime.UtcNow
        };

        return productRepository.Add(product);
    }

    public Product? Update(Guid id, UpdateProductRequest request)
    {
        var product = GetById(id);
        if (product is null)
        {
            return null;
        }

        product.Name = request.Name.Trim();
        product.Description = request.Description?.Trim();
        product.Price = request.Price;
        product.Stock = request.Stock;

        return productRepository.Update(product);
    }

    public bool Delete(Guid id)
    {
        return productRepository.Delete(id);
    }
}
