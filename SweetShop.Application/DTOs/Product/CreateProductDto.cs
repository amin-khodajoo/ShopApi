using System.ComponentModel.DataAnnotations;

namespace SweetShop.Application.DTOs.Product;

public class CreateProductDto
{
    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = null!;

    [Range(0.01, 100000000)]
    public decimal Price { get; set; }

    [Range(0, 1000000)]
    public int Stock { get; set; }

    public int CategoryId { get; set; }
}