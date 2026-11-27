using System.ComponentModel.DataAnnotations;

namespace MenuApi.Models.Requests;

public class ProductRequest
{
    [Required]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    [Range(0, int.MaxValue)]
    public int Price { get; set; }
    public string? ImageUrl { get; set; }
    public bool Featured { get; set; }
    public int CategoryId { get; set; }
}
