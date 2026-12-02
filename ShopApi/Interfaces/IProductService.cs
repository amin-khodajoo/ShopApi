using ShopApi.DTOs.Product;

namespace ShopApi.Interfaces;

public interface IProductService
{
    Task<List<ProductDto>> GetAllAsync();

    Task<ProductDto?> GetByIdAsync(int id);

    Task<ProductDto> CreateAsync(CreateProductDto dto);

    Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto);

    Task DeleteAsync(int id);
}