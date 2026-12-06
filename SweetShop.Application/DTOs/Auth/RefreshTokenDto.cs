using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Auth;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}