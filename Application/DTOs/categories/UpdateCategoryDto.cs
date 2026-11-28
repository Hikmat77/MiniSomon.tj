using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.categories;

public class UpdateCategoryDto
{
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
