using MenuApi.Entities;
using MenuApi.Models.Requests;
using MenuApi.Models.Responses;
using MenuApi.Repositories.Interfaces;
using MenuApi.Services.Interfaces;

namespace MenuApi.Services.Implementations;

public class CategoryService(ICategoryRepository categoryRepository) : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public List<CategoryResponse> GetAllByUserId(int userId)
    {
        return _categoryRepository.GetAllByUserId(userId).Select(ToResponse).ToList();
    }

    public CategoryResponse Create(int userId, CategoryRequest request)
    {
        var category = new Category
        {
            Name = request.Name,
            Description = request.Description,
            ImageUrl = request.ImageUrl,
            UserId = userId
        };

        return ToResponse(_categoryRepository.Create(category));
    }

    public CategoryResponse? Update(int userId, int categoryId, CategoryRequest request)
    {
        var category = _categoryRepository.GetById(categoryId);
        if (category is null || category.UserId != userId) return null;

        category.Name = request.Name;
        category.Description = request.Description;
        category.ImageUrl = request.ImageUrl;
        _categoryRepository.Update(category);

        return ToResponse(category);
    }

    public bool Delete(int userId, int categoryId)
    {
        var category = _categoryRepository.GetById(categoryId);
        if (category is null || category.UserId != userId) return false;

        _categoryRepository.Delete(category);
        return true;
    }

    private static CategoryResponse ToResponse(Category category)
    {
        return new CategoryResponse
        {
            Id = category.Id,
            Name = category.Name,
            Description = category.Description,
            ImageUrl = category.ImageUrl
        };
    }
}
