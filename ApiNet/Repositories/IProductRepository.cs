using ApiNet.Models;

namespace ApiNet.Repositories;

public interface IProductRepository
{
    IReadOnlyList<Product> GetAll();
    Product? GetById(Guid id);
    Product Add(Product product);
    Product Update(Product product);
    bool Delete(Guid id);
}
