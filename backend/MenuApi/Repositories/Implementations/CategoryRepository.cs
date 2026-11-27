using MenuApi.Data;
using MenuApi.Entities;
using MenuApi.Repositories.Interfaces;

namespace MenuApi.Repositories.Implementations;

public class CategoryRepository(MenuContext context) : ICategoryRepository
{
    private readonly MenuContext _context = context;

    public List<Category> GetAllByUserId(int userId)
    {
        return _context.Categories
            .Where(c => c.UserId == userId)
            .ToList();
    }

    public Category? GetById(int id)
    {
        return _context.Categories.FirstOrDefault(c => c.Id == id);
    }

    public Category Create(Category category)
    {
        _context.Categories.Add(category);
        _context.SaveChanges();
        return category;
    }

    public void Update(Category category)
    {
        _context.Categories.Update(category);
        _context.SaveChanges();
    }

    public void Delete(Category category)
    {
        _context.Categories.Remove(category);
        _context.SaveChanges();
    }
}
