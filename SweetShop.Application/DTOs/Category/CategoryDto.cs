namespace SweetShop.Application.DTOs.Category;

public class CategoryDto
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public int ProductsCount { get; set; }
}