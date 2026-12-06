using SweetShop.Domain.Entities;

namespace SweetShop.Application.Interfaces.Repositories;

public interface IAuthRepo
{
    Task<User?> GetUserByEmailAsync(string email);

    Task<bool> EmailExistsAsync(string email);

    Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash);

    Task<PasswordResetCode?> GetLatestPasswordResetCodeAsync(int userId);

    Task<List<PasswordResetCode>> GetUnusedPasswordResetCodesAsync(int userId);

    Task<List<RefreshToken>> GetActiveRefreshTokensByUserIdAsync(int userId);

    Task AddUserAsync(User user);

    Task AddRefreshTokenAsync(RefreshToken token);

    Task AddPasswordResetCodeAsync(PasswordResetCode code);

    void UpdateRefreshToken(RefreshToken token);

    void UpdatePasswordResetCode(PasswordResetCode code);

    void UpdateUser(User user);

    Task SaveAsync();
}
