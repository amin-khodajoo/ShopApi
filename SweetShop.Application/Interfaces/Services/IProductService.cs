using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Product;

namespace SweetShop.Application.Interfaces.Services;

public interface IProductService
{
    Task<ServiceResult<List<ProductDto>>> GetAllAsync();

    Task<ServiceResult<ProductDto>> GetByIdAsync(int id);

    Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto);

    Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductDto dto);

    Task<ServiceResult> DeleteAsync(int id);
}
