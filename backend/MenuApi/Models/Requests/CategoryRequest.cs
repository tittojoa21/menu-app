using System.ComponentModel.DataAnnotations;

namespace MenuApi.Models.Requests;

public class CategoryRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? ImageUrl { get; set; }
}
