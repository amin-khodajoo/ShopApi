using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Category;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;

namespace SweetShop.Application.Services;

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
    public async Task<ServiceResult<List<CategoryDto>>> GetAllAsync()
    {
        var categories = await _repo.GetAllAsync();

        return ServiceResult<List<CategoryDto>>.Ok(categories.Select(MapToDto).ToList());
    }
    #endregion

    #region [ GetById ]
    public async Task<ServiceResult<CategoryDto>> GetByIdAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);

        if (category == null)
            return ServiceResult<CategoryDto>.NotFound("Category not found.");

        return ServiceResult<CategoryDto>.Ok(MapToDto(category));
    }
    #endregion

    #region [ Create ]
    public async Task<ServiceResult<CategoryDto>> CreateAsync(CreateCategoryDto dto)
    {
        var category = new Category
        {
            Name = dto.Name
        };

        await _repo.AddAsync(category);
        await _repo.SaveAsync();

        return ServiceResult<CategoryDto>.Ok(MapToDto(category));
    }
    #endregion

    #region [ Update ]
    public async Task<ServiceResult<CategoryDto>> UpdateAsync(int id, UpdateCategoryDto dto)
    {
        var category = await _repo.GetByIdAsync(id);

        if (category == null)
            return ServiceResult<CategoryDto>.NotFound("Category not found.");

        category.Name = dto.Name;

        _repo.Update(category);
        await _repo.SaveAsync();

        return ServiceResult<CategoryDto>.Ok(MapToDto(category));
    }
    #endregion

    #region [ Delete ]
    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var category = await _repo.GetByIdAsync(id);

        if (category == null)
            return ServiceResult.NotFound("Category not found.");

        if (category.Products.Any())
            return ServiceResult.BadRequest(
                "Cannot delete category with products.");

        _repo.Delete(category);
        await _repo.SaveAsync();

        return ServiceResult.NoContent();
    }
    #endregion

    #region [ MapToDto (private) ]
    private static CategoryDto MapToDto(Category category)
    {
        return new CategoryDto
        {
            Id = category.Id,
            Name = category.Name,
            ProductsCount = category.Products?.Count ?? 0
        };
    }
    #endregion
}
