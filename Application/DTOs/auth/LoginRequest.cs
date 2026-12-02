using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.auth;

public class LoginRequest
{
    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required, MaxLength(128)]
    public string Password { get; set; } = string.Empty;
}
