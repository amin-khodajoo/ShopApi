using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.User;

public class UpdateUserDto
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = null!;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;
}