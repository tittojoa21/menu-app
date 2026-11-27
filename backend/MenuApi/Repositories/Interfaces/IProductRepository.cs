using MenuApi.Entities;

namespace MenuApi.Repositories.Interfaces;

public interface IProductRepository
{
    List<Product> GetAllByUserId(int userId, int? categoryId);
    Product? GetById(int id);
    Product Create(Product product);
    void Update(Product product);
    void UpdateMany(List<Product> products);
    void Delete(Product product);
}
