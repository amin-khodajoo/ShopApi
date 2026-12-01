using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Auth;

public class LogoutDto
{
    [Required]
    public string RefreshToken { get; set; } = null!;
}