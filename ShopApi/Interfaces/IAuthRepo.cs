using ShopApi.Entities;

namespace ShopApi.Interfaces;

public interface IAuthRepo
{
    Task<User?> GetUserByEmailAsync(string email);

    Task<User?> GetUserByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email);

    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);

    Task AddUserAsync(User user);

    Task AddRefreshTokenAsync(RefreshToken refreshToken);

    void UpdateRefreshToken(RefreshToken refreshToken);

    Task SaveAsync();
}