using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IAuthRepo
{
    Task<User?> GetUserByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);

    Task AddUserAsync(User user);

    Task AddRefreshTokenAsync(RefreshToken token);

    void UpdateRefreshToken(RefreshToken token);

    Task SaveAsync();
}