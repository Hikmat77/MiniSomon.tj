using System.ComponentModel.DataAnnotations;

namespace Domain.Filters;

public class AdFilter : PaginationParameters
{
    public string? Title { get; set; }

    [Range(0, 9999999999.99)]
    public decimal? MinPrice { get; set; }

    [Range(0, 9999999999.99)]
    public decimal? MaxPrice { get; set; }

    [RegularExpression("(?i)^(asc|desc)$", ErrorMessage = "Order must be 'asc' or 'desc'.")]
    public string? Order { get; set; }

    public int? CategoryId { get; set; }
    public int? UserId { get; set; }
}
