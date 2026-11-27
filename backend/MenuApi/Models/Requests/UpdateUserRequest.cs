using System.ComponentModel.DataAnnotations;

namespace MenuApi.Models.Requests;

public class UpdateUserRequest
{
    [Required]
    public string RestaurantName { get; set; } = string.Empty;
    [Required]
    public string FirstName { get; set; } = string.Empty;
    [Required]
    public string LastName { get; set; } = string.Empty;
    [Required]
    public string Address { get; set; } = string.Empty;
    [Required]
    public string PhoneNumber { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
}
