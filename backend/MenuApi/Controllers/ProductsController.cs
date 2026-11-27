using MenuApi.Extensions;
using MenuApi.Models.Requests;
using MenuApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuApi.Controllers;

[Authorize]
[Route("api/products")]
[ApiController]
public class ProductsController(IProductService productService) : ControllerBase
{
    private readonly IProductService _productService = productService;

    [AllowAnonymous]
    [HttpGet("~/api/users/{userId:int}/products")]
    public IActionResult GetAllByUser(int userId, [FromQuery] int? categoryId)
    {
        return Ok(_productService.GetAllByUserId(userId, categoryId));
    }

    [AllowAnonymous]
    [HttpGet("{productId:int}")]
    public IActionResult GetById(int productId)
    {
        var product = _productService.GetById(productId);
        if (product is null) return NotFound();

        return Ok(product);
    }

    [HttpGet("me")]
    public IActionResult GetMine()
    {
        return Ok(_productService.GetAllByUserId(User.GetUserId(), null));
    }

    [HttpPost]
    public IActionResult Create(ProductRequest request)
    {
        var product = _productService.Create(User.GetUserId(), request);
        if (product is null) return BadRequest("La categoría no existe.");

        return Created($"api/products/{product.Id}", product);
    }

    [HttpPut("{productId:int}")]
    public IActionResult Update(int productId, ProductRequest request)
    {
        var product = _productService.Update(User.GetUserId(), productId, request);
        if (product is null) return NotFound();

        return Ok(product);
    }

    [HttpDelete("{productId:int}")]
    public IActionResult Delete(int productId)
    {
        if (!_productService.Delete(User.GetUserId(), productId)) return NotFound();

        return NoContent();
    }

    [HttpPut("{productId:int}/discount")]
    public IActionResult SetDiscount(int productId, DiscountRequest request)
    {
        var product = _productService.SetDiscount(User.GetUserId(), productId, request.Discount);
        if (product is null) return NotFound();

        return Ok(product);
    }

    [HttpPut("{productId:int}/happy-hour")]
    public IActionResult SetHappyHour(int productId, HappyHourRequest request)
    {
        var product = _productService.SetHappyHour(User.GetUserId(), productId, request.HasHappyHour);
        if (product is null) return NotFound();

        return Ok(product);
    }

    [HttpPut("me/prices")]
    public IActionResult IncreasePrices(PriceIncreaseRequest request)
    {
        return Ok(_productService.IncreasePrices(User.GetUserId(), request.Percentage));
    }
}
