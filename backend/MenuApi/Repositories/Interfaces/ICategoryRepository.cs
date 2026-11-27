using MenuApi.Entities;

namespace MenuApi.Repositories.Interfaces;

public interface ICategoryRepository
{
    List<Category> GetAllByUserId(int userId);
    Category? GetById(int id);
    Category Create(Category category);
    void Update(Category category);
    void Delete(Category category);
}
