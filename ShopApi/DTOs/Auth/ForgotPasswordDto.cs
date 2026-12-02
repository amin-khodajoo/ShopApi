using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Auth;

public class ForgotPasswordDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}