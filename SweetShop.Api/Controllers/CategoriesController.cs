using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SweetShop.Application.DTOs.Category;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly ICategoryService _service;

    #region [ Ctor ]
    public CategoriesController(ICategoryService service)
    {
        _service = service;
    }
    #endregion

    #region [ GetAll ]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _service.GetAllAsync();

        return result.ToActionResult();
    }
    #endregion

    #region [ GetById ]
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _service.GetByIdAsync(id);

        return result.ToActionResult();
    }
    #endregion

    #region [ Create ]
    [Authorize(Roles = "admin")]
    [HttpPost]
    public async Task<IActionResult> Create(CreateCategoryDto dto)
    {
        var result = await _service.CreateAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Update ]
    [Authorize(Roles = "admin")]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateCategoryDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Delete ]
    [Authorize(Roles = "admin")]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        return result.ToActionResult();
    }
    #endregion
}
