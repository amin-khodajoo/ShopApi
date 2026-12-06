using SweetShop.Application.Common;
using SweetShop.Application.Common.Pagination;
using SweetShop.Application.DTOs.User;

namespace SweetShop.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<PagedResult<UserDto>>> GetAllAsync(UserQueryDto query);

    Task<ServiceResult<UserDto>> GetByIdAsync(int id);

    Task<ServiceResult<UserDto>> UpdateAsync(int id, UpdateUserDto dto);

    Task<ServiceResult> DeleteAsync(int id);
}
