using ShopApi.Common.Pagination;
using ShopApi.DTOs.User;

namespace ShopApi.Interfaces;

public interface IUserService
{
    Task<PagedResult<UserDto>> GetAllAsync(UserQueryDto query);

    Task<UserDto?> GetByIdAsync(int id);

    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);

    Task DeleteAsync(int id);
}