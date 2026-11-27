namespace MenuApi.Entities;

public class User
{
    public int Id { get; set; }
    public string RestaurantName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public List<Category> Categories { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}
