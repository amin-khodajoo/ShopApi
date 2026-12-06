using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Domain.Entities;
using SweetShop.Infrastructure.Persistence;

namespace SweetShop.Infrastructure.Repositories;

public class AuthRepo : IAuthRepo
{
    private readonly SweetShopDbContext _context;
    private readonly ILogger<AuthRepo> _logger;

    #region [ Ctor ]
    public AuthRepo(SweetShopDbContext context, ILogger<AuthRepo> logger)
    {
        _context = context;
        _logger = logger;
    }
    #endregion

    #region [ GetUserByEmail ]
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting user by email.");
            throw;
        }
    }
    #endregion

    #region [ EmailExists ]
    public async Task<bool> EmailExistsAsync(string email)
    {
        try
        {
            return await _context.Users
                .AnyAsync(u => u.Email == email);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while checking if email exists.");
            throw;
        }
    }
    #endregion

    #region [ GetRefreshToken ]
    public async Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
    {
        try
        {
            return await _context.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting refresh token.");
            throw;
        }
    }
    #endregion

    #region [ GetLatestPasswordResetCode ]
    public async Task<PasswordResetCode?> GetLatestPasswordResetCodeAsync(
        int userId)
    {
        try
        {
            return await _context.PasswordResetCodes
                .Where(p => p.UserId == userId && p.UsedAt == null)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting latest password reset code for user {UserId}.", userId);
            throw;
        }
    }
    #endregion

    #region [ GetUnusedPasswordResetCode ]
    public async Task<List<PasswordResetCode>> GetUnusedPasswordResetCodesAsync(
        int userId)
    {
        try
        {
            return await _context.PasswordResetCodes
                .Where(p => p.UserId == userId && p.UsedAt == null)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting unused password reset codes for user {UserId}.", userId);
            throw;
        }
    }
    #endregion

    #region [ GetActiveRefreshTokensByUserId ]
    public async Task<List<RefreshToken>> GetActiveRefreshTokensByUserIdAsync(
        int userId)
    {
        try
        {
            return await _context.RefreshTokens
                .Where(t => t.UserId == userId && t.RevokedAt == null)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while getting active refresh tokens for user {UserId}.", userId);
            throw;
        }
    }
    #endregion

    #region [ AddUser ]
    public async Task AddUserAsync(User user)
    {
        try
        {
            await _context.Users.AddAsync(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding user.");
            throw;
        }
    }
    #endregion

    #region [ AddRefreshToken ]
    public async Task AddRefreshTokenAsync(RefreshToken token)
    {
        try
        {
            await _context.RefreshTokens.AddAsync(token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding refresh token.");
            throw;
        }
    }
    #endregion

    #region [ AddPasswordResetCode ]
    public async Task AddPasswordResetCodeAsync(PasswordResetCode code)
    {
        try
        {
            await _context.PasswordResetCodes.AddAsync(code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while adding password reset code.");
            throw;
        }
    }
    #endregion

    #region [ UpdateRefreshToken ]
    public void UpdateRefreshToken(RefreshToken token)
    {
        try
        {
            _context.RefreshTokens.Update(token);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating refresh token.");
            throw;
        }
    }
    #endregion

    #region [ UpdatePasswordResetCode ]
    public void UpdatePasswordResetCode(PasswordResetCode code)
    {
        try
        {
            _context.PasswordResetCodes.Update(code);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating password reset code.");
            throw;
        }
    }
    #endregion

    #region [ UpdateUser ]
    public void UpdateUser(User user)
    {
        try
        {
            _context.Users.Update(user);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while updating user.");
            throw;
        }
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Database update error while saving auth changes.");
            throw;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database error while saving auth changes.");
            throw;
        }
    }
    #endregion
}
