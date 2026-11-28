using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.users;

public class UpdateUserDto
{
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    public string Password { get; set; } = string.Empty;
}
