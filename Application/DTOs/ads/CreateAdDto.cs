using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.ads;

public class CreateAdDto
{
    [MaxLength(150)]
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }

    [MaxLength(100)]
    public string Location { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int UserId { get; set; }
    public int CategoryId { get; set; }
}
