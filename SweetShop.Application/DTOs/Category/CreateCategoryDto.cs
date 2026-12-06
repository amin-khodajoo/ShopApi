using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Category;

public class CreateCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}