using System.ComponentModel.DataAnnotations;

namespace MenuApi.Models.Requests;

public class PriceIncreaseRequest
{
    [Range(1, 1000)]
    public int Percentage { get; set; }
}
