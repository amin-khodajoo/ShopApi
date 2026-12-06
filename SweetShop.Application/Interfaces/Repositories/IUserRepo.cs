using SweetShop.Application.Common.Pagination;
using SweetShop.Application.DTOs.User;
using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface IUserRepo
{
    Task<PagedResult<User>> GetAllAsync(UserQueryDto query);

    Task<User?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    void Update(User user);

    void Delete(User user);

    Task SaveAsync();
}
