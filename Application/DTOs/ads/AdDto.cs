using Application.DTOs.categories;
using Application.DTOs.users;

namespace Application.DTOs.ads;

public class AdDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Location { get; set; } = string.Empty;
    public string? ImageUrl { get; set; }
    public int ViewsCount { get; set; }
    public string Status { get; set; } = string.Empty;
    public int UserId { get; set; }
    public int CategoryId { get; set; }
    public DateTime CreatedAt { get; set; }
    public UserDto? User { get; set; }
    public CategoryDto? Category { get; set; }
}
