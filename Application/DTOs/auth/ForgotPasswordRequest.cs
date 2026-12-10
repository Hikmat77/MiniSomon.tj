using System.ComponentModel.DataAnnotations;

namespace Application.DTOs.auth;

public sealed class ForgotPasswordRequest
{
    [Required, EmailAddress, MaxLength(100)]
    public string Email { get; set; } = string.Empty;
}