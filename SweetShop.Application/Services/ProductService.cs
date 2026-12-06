using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Product;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;

namespace SweetShop.Application.Services;

public class ProductService : IProductService
{
    private readonly IProductRepo _repo;
    private readonly ICategoryRepo _categoryRepo;

    #region [ Ctor ]
    public ProductService(
        IProductRepo repo,
        ICategoryRepo categoryRepo)
    {
        _repo = repo;
        _categoryRepo = categoryRepo;
    }
    #endregion

    #region [ GetAll ]
    public async Task<ServiceResult<List<ProductDto>>> GetAllAsync()
    {
        var products = await _repo.GetAllAsync();

        return ServiceResult<List<ProductDto>>.Ok(products.Select(MapToDto).ToList());
    }
    #endregion

    #region [ GetById ]
    public async Task<ServiceResult<ProductDto>> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
            return ServiceResult<ProductDto>.NotFound("Product not found.");

        return ServiceResult<ProductDto>.Ok(MapToDto(product));
    }
    #endregion

    #region [ Create ]
    public async Task<ServiceResult<ProductDto>> CreateAsync(CreateProductDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);

        if (category == null)
            return ServiceResult<ProductDto>.BadRequest("Category not found.");

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };

        await _repo.AddAsync(product);
        await _repo.SaveAsync();

        return ServiceResult<ProductDto>.Created(MapToDto(await _repo.GetByIdAsync(product.Id) ?? product));
    }
    #endregion

    #region [ Update ]
    public async Task<ServiceResult<ProductDto>> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
            return ServiceResult<ProductDto>.NotFound("Product not found.");

        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);

        if (category == null)
            return ServiceResult<ProductDto>.NotFound("Category not found.");

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;

        _repo.Update(product);
        await _repo.SaveAsync();

        return ServiceResult<ProductDto>.Ok(MapToDto(product));
    }
    #endregion

    #region [ Delete ]
    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
            return ServiceResult.NotFound("Product not found.");

        _repo.Delete(product);
        await _repo.SaveAsync();

        return ServiceResult.NoContent();
    }
    #endregion

    #region [ MapToDto (private) ]
    private static ProductDto MapToDto(Product product)
    {
        return new ProductDto
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price,
            Stock = product.Stock,
            CategoryId = product.CategoryId,
            CategoryName = product.Category?.Name ?? ""
        };
    }
    #endregion
}
