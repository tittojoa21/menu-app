using MenuApi.Models.Requests;
using MenuApi.Models.Responses;

namespace MenuApi.Services.Interfaces;

public interface IProductService
{
    List<ProductResponse> GetAllByUserId(int userId, int? categoryId);
    ProductResponse? GetById(int productId);
    ProductResponse? Create(int userId, ProductRequest request);
    ProductResponse? Update(int userId, int productId, ProductRequest request);
    bool Delete(int userId, int productId);
    ProductResponse? SetDiscount(int userId, int productId, int discount);
    ProductResponse? SetHappyHour(int userId, int productId, bool hasHappyHour);
    List<ProductResponse> IncreasePrices(int userId, int percentage);
}
