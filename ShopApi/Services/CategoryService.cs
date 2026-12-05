using ShopApi.DTOs.Category;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepo _repo;

    #region [ Ctor ]
    public CategoryService(ICategoryRepo repo)
    {
        _repo = repo;
    }
    #endregion

    #region [ GetAll ]
    public async Task<List<CategoryDto>> GetAllAsync()
    {
        var categories = await _repo.GetAllAsync();

        return categories.Select(MapToDto).ToList();
    }
    #endregion

    #region [ GetById ]
    public async Task<CategoryDto?> GetByIdAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);

        return category == null ? null : MapToDto(category);
    }
    #endregion

    #region [ Create ]
    public async Task<CategoryDto> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        await _repo.AddAsync(category);
        await _repo.SaveAsync();

        return MapToDto(category);
    }
    #endregion
    
    #region [ Update ]
    public async Task<CategoryDto> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _repo.GetByIdAsync(id);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        category.Name = dto.Name;

        _repo.Update(category);
        await _repo.SaveAsync();

        return MapToDto(category);
    }
    #endregion

    #region [ Delete ]
    public async Task DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);

        if (category == null)
            throw new KeyNotFoundException("Category not found.");

        if (category.Products.Any())
            throw new InvalidOperationException(
                "Cannot delete category with products.");

        _repo.Delete(category);
        await _repo.SaveAsync();
    }
    #endregion

    #region [ MapToDto (private) ]
    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            ProductsCount = category.Products.Count
        };
    }
    #endregion
}