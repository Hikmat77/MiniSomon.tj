using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.categories;

public class CreateCategoryDto
{
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
