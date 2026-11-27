using MenuApi.Models.Requests;
using MenuApi.Models.Responses;

namespace MenuApi.Services.Interfaces;

public interface ICategoryService
{
    List<CategoryResponse> GetAllByUserId(int userId);
    CategoryResponse Create(int userId, CategoryRequest request);
    CategoryResponse? Update(int userId, int categoryId, CategoryRequest request);
    bool Delete(int userId, int categoryId);
}
