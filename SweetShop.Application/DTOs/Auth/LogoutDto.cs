using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Auth;

public class LogoutDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}