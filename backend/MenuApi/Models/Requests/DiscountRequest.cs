using System.ComponentModel.DataAnnotations;

namespace MenuApi.Models.Requests;

public class DiscountRequest
{
    [Range(0, 100)]
    public int Discount { get; set; }
}
