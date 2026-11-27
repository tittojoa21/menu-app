using MenuApi.Entities;
using MenuApi.Models.Requests;
using MenuApi.Models.Responses;
using MenuApi.Repositories.Interfaces;
using MenuApi.Services.Interfaces;

namespace MenuApi.Services.Implementations;

public class ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository) : IProductService
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly ICategoryRepository _categoryRepository = categoryRepository;

    public List<ProductResponse> GetAllByUserId(int userId, int? categoryId)
    {
        return _productRepository.GetAllByUserId(userId, categoryId).Select(ToResponse).ToList();
    }

    public ProductResponse? GetById(int productId)
    {
        var product = _productRepository.GetById(productId);
        if (product is null) return null;
        return ToResponse(product);
    }

    public ProductResponse? Create(int userId, ProductRequest request)
    {
        if (!CategoryBelongsToUser(request.CategoryId, userId)) return null;

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImageUrl = request.ImageUrl,
            Featured = request.Featured,
            CategoryId = request.CategoryId,
            UserId = userId
        };

        return ToResponse(_productRepository.Create(product));
    }

    public ProductResponse? Update(int userId, int productId, ProductRequest request)
    {
        var product = GetOwnProduct(userId, productId);
        if (product is null) return null;
        if (!CategoryBelongsToUser(request.CategoryId, userId)) return null;

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.ImageUrl = request.ImageUrl;
        product.Featured = request.Featured;
        product.CategoryId = request.CategoryId;
        _productRepository.Update(product);

        return ToResponse(product);
    }

    public bool Delete(int userId, int productId)
    {
        var product = GetOwnProduct(userId, productId);
        if (product is null) return false;

        _productRepository.Delete(product);
        return true;
    }

    public ProductResponse? SetDiscount(int userId, int productId, int discount)
    {
        var product = GetOwnProduct(userId, productId);
        if (product is null) return null;

        product.Discount = discount;
        _productRepository.Update(product);

        return ToResponse(product);
    }

    public ProductResponse? SetHappyHour(int userId, int productId, bool hasHappyHour)
    {
        var product = GetOwnProduct(userId, productId);
        if (product is null) return null;

        product.HasHappyHour = hasHappyHour;
        _productRepository.Update(product);

        return ToResponse(product);
    }

    public List<ProductResponse> IncreasePrices(int userId, int percentage)
    {
        var products = _productRepository.GetAllByUserId(userId, null);

        foreach (var product in products)
        {
            product.Price = (int)Math.Round(product.Price * (1 + percentage / 100.0));
        }
        _productRepository.UpdateMany(products);

        return products.Select(ToResponse).ToList();
    }

    private Product? GetOwnProduct(int userId, int productId)
    {
        var product = _productRepository.GetById(productId);
        if (product is null || product.UserId != userId) return null;
        return product;
    }

    private bool CategoryBelongsToUser(int categoryId, int userId)
    {
        var category = _categoryRepository.GetById(categoryId);
        return category is not null && category.UserId == userId;
    }

    private static ProductResponse ToResponse(Product product)
    {
        return new ProductResponse
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            FinalPrice = product.Price - product.Price * product.Discount / 100,
            ImageUrl = product.ImageUrl,
            Featured = product.Featured,
            Discount = product.Discount,
            HasHappyHour = product.HasHappyHour,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? string.Empty,
            UserId = product.UserId
        };
    }
}
