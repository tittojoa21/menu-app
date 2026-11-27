using MenuApi.Extensions;
using MenuApi.Models.Requests;
using MenuApi.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MenuApi.Controllers;

[Authorize]
[Route("api/categories")]
[ApiController]
public class CategoriesController(ICategoryService categoryService) : ControllerBase
{
    private readonly ICategoryService _categoryService = categoryService;

    [AllowAnonymous]
    [HttpGet("~/api/users/{userId:int}/categories")]
    public IActionResult GetAllByUser(int userId)
    {
        return Ok(_categoryService.GetAllByUserId(userId));
    }

    [HttpGet("me")]
    public IActionResult GetMine()
    {
        return Ok(_categoryService.GetAllByUserId(User.GetUserId()));
    }

    [HttpPost]
    public IActionResult Create(CategoryRequest request)
    {
        var category = _categoryService.Create(User.GetUserId(), request);

        return Created($"api/categories/{category.Id}", category);
    }

    [HttpPut("{categoryId:int}")]
    public IActionResult Update(int categoryId, CategoryRequest request)
    {
        var category = _categoryService.Update(User.GetUserId(), categoryId, request);
        if (category is null) return NotFound();

        return Ok(category);
    }

    [HttpDelete("{categoryId:int}")]
    public IActionResult Delete(int categoryId)
    {
        if (!_categoryService.Delete(User.GetUserId(), categoryId)) return NotFound();

        return NoContent();
    }
}
