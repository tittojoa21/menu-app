namespace MenuApi.Models.Responses;

public class ProductResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Price { get; set; }
    public int FinalPrice { get; set; }
    public string? ImageUrl { get; set; }
    public bool Featured { get; set; }
    public int Discount { get; set; }
    public bool HasHappyHour { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public int UserId { get; set; }
}
