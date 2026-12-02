using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IUserRepo
{
    Task<List<User>> GetAllAsync();

    Task<User?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    void Update(User user);

    void Delete(User user);

    Task SaveAsync();
}