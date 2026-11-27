using MenuApi.Data;
using MenuApi.Entities;
using MenuApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace MenuApi.Repositories.Implementations;

public class ProductRepository(MenuContext context) : IProductRepository
{
    private readonly MenuContext _context = context;

    public List<Product> GetAllByUserId(int userId, int? categoryId)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Where(p => p.UserId == userId);

        if (categoryId is not null)
        {
            query = query.Where(p => p.CategoryId == categoryId);
        }

        return query.ToList();
    }

    public Product? GetById(int id)
    {
        return _context.Products
            .Include(p => p.Category)
            .FirstOrDefault(p => p.Id == id);
    }

    public Product Create(Product product)
    {
        _context.Products.Add(product);
        _context.SaveChanges();
        _context.Entry(product).Reference(p => p.Category).Load();
        return product;
    }

    public void Update(Product product)
    {
        _context.Products.Update(product);
        _context.SaveChanges();
        _context.Entry(product).Reference(p => p.Category).Load();
    }

    public void UpdateMany(List<Product> products)
    {
        _context.Products.UpdateRange(products);
        _context.SaveChanges();
    }

    public void Delete(Product product)
    {
        _context.Products.Remove(product);
        _context.SaveChanges();
    }
}
