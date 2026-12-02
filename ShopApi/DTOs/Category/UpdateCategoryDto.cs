using System.ComponentModel.DataAnnotations;

namespace ShopApi.DTOs.Category;

public class UpdateCategoryDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;
}