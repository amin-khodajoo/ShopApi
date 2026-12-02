using ShopApi.DTOs.User;

namespace ShopApi.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllAsync();

    Task<UserDto?> GetByIdAsync(int id);

    Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);

    Task DeleteAsync(int id);
}