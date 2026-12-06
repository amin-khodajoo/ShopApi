using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SweetShop.Application.DTOs.User;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "admin")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    #region [ Ctor ]
    public UsersController(IUserService service)
    {
        _service = service;
    }
    #endregion

    #region [ GetAll ]
    [HttpGet]
    public async Task<IActionResult> GetAll(
        [FromQuery] UserQueryDto query)
    {
        var result = await _service.GetAllAsync(query);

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

    #region [ Update ]
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(
        int id,
        UpdateUserDto dto)
    {
        var result = await _service.UpdateAsync(id, dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Delete ]
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _service.DeleteAsync(id);

        return result.ToActionResult();
    }
    #endregion
}
