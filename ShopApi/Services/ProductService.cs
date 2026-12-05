using ShopApi.DTOs.Product;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Services;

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
    public async Task<List<ProductDto>> GetAllAsync()
    {
        var products = await _repo.GetAllAsync();

        return products.Select(MapToDto).ToList();
    }
    #endregion

    #region [ GetById ]
    public async Task<ProductDto?> GetByIdAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);

        return product == null ? null : MapToDto(product);
    }
    #endregion

    #region [ Create ]
    public async Task<ProductDto> CreateAsync(CreateProductDto dto)
    {
        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        var product = new Product
        {
            Name = dto.Name,
            Price = dto.Price,
            Stock = dto.Stock,
            CategoryId = dto.CategoryId
        };

        await _repo.AddAsync(product);
        await _repo.SaveAsync();

        return MapToDto(await _repo.GetByIdAsync(product.Id) ?? product);
    }
    #endregion

    #region [ Update ]
    public async Task<ProductDto> UpdateAsync(int id, UpdateProductDto dto)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        product.Name = dto.Name;
        product.Price = dto.Price;
        product.Stock = dto.Stock;
        product.CategoryId = dto.CategoryId;

        _repo.Update(product);
        await _repo.SaveAsync();

        return MapToDto(product);
    }
    #endregion

    #region [ Delete ]
    public async Task DeleteAsync(int id)
    {
        var product = await _repo.GetByIdAsync(id);

        if (product == null)
            throw new KeyNotFoundException("Product not found.");

        _repo.Delete(product);
        await _repo.SaveAsync();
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