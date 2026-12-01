using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Auth;

public class RefreshTokenDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}