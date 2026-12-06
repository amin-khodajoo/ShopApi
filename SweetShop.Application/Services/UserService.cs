using SweetShop.Application.Common;
using SweetShop.Application.Common.Pagination;
using SweetShop.Application.DTOs.User;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepo _repo;

    #region [ Ctor ]
    public UserService(IUserRepo repo)
    {
        _repo = repo;
    }
    #endregion

    #region [ GetAll ]
    public async Task<ServiceResult<PagedResult<UserDto>>> GetAllAsync(UserQueryDto query)
    {
        if (query.PageSize < 1)
            return ServiceResult<PagedResult<UserDto>>.BadRequest("PageSize must be greater than 0.");

        query.Page = Math.Max(1, query.Page);

        query.PageSize = Math.Clamp(query.PageSize, 1, 500);

        var result = await _repo.GetAllAsync(query);

        return ServiceResult<PagedResult<UserDto>>.Ok(new PagedResult<UserDto>
        {
            Items = result.Items.Select(u => new UserDto
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role
            }).ToList(),

            Page = result.Page,
            PageSize = result.PageSize,
            TotalCount = result.TotalCount
        });
    }
    #endregion

    #region [ GetById ]
    public async Task<ServiceResult<UserDto>> GetByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return ServiceResult<UserDto>.NotFound("User not found.");

        return ServiceResult<UserDto>.Ok(new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        });
    }
    #endregion

    #region [ Update ]
    public async Task<ServiceResult<UserDto>> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return ServiceResult<UserDto>.NotFound("User not found.");

        var email = dto.Email.Trim().ToLowerInvariant();

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
            && await _repo.EmailExistsAsync(email))
        {
            return ServiceResult<UserDto>.BadRequest("Email already exists.");
        }

        user.FullName = dto.FullName.Trim();
        user.Email = email;

        _repo.Update(user);
        await _repo.SaveAsync();

        return ServiceResult<UserDto>.Ok(new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        });
    }
    #endregion

    #region [ Delete ]
    public async Task<ServiceResult> DeleteAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return ServiceResult.NotFound("User not found.");

        _repo.Delete(user);
        await _repo.SaveAsync();

        return ServiceResult.NoContent();
    }
    #endregion
}
