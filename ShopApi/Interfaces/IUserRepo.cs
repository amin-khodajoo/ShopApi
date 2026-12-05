using ShopApi.Common.Pagination;
using ShopApi.DTOs.User;
using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IUserRepo
{
    Task<PagedResult<User>> GetAllAsync(UserQueryDto query);

    Task<User?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    void Update(User user);

    void Delete(User user);

    Task SaveAsync();
}