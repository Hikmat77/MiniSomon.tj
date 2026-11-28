namespace Domain.Entities;

public class Ad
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
    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public List<Favorite> Favorites { get; set; } = [];
}
