using ShopApi.Common.Pagination;
using ShopApi.DTOs.User;
using ShopApi.Interfaces;

namespace ShopApi.Services;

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
    public async Task<PagedResult<UserDto>> GetAllAsync(UserQueryDto query)
    {
        // NEW: Validate pagination
        query.Page = Math.Max(1, query.Page);

        query.PageSize = Math.Clamp(query.PageSize, 1, 500);

        // NEW: Get paginated users
        var result = await _repo.GetAllAsync(query);

        // NEW: Map entities to DTOs
        return new PagedResult<UserDto>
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
        };
    }
    #endregion

    #region [ GetById ] 
    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            return null;

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
    #endregion

    #region [ Update ]
    public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            throw new KeyNotFoundException("User not found.");

        var email = dto.Email.Trim().ToLowerInvariant();

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase)
            && await _repo.EmailExistsAsync(email))
        {
            throw new InvalidOperationException("Email already exists.");
        }

        user.FullName = dto.FullName.Trim();
        user.Email = email;

        _repo.Update(user);
        await _repo.SaveAsync();

        return new UserDto
        {
            Id = user.Id,
            FullName = user.FullName,
            Email = user.Email,
            Role = user.Role
        };
    }
    #endregion

    #region [ Delete ]
    public async Task DeleteAsync(int id)
    {
        var user = await _repo.GetByIdAsync(id);

        if (user == null)
            throw new KeyNotFoundException("User not found.");

        _repo.Delete(user);
        await _repo.SaveAsync();
    }
    #endregion
}