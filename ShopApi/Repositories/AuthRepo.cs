using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class AuthRepo : IAuthRepo
{
    private readonly AppDbContext _context;

    #region [ Ctor ]
    public AuthRepo(AppDbContext context)
    {
        _context = context;
    }
    #endregion

    #region [ GetUserByEmail ]
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }
    #endregion

    #region [ EmailExists ]
    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }
    #endregion

    #region [ GetRefreshToken ]
    public async Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
    }
    #endregion

    #region [ GetLatestPasswordResetCode ]
    public async Task<PasswordResetCode?> GetLatestPasswordResetCodeAsync(
        int userId)
    {
        return await _context.PasswordResetCodes
            .Where(p => p.UserId == userId && p.UsedAt == null)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();
    }
    #endregion

    #region [ GetUnusedPasswordResetCode ]
    public async Task<List<PasswordResetCode>> GetUnusedPasswordResetCodesAsync(
        int userId)
    {
        return await _context.PasswordResetCodes
            .Where(p => p.UserId == userId && p.UsedAt == null)
            .ToListAsync();
    }
    #endregion

    #region [ GetActiveRefreshTokensByUserId ]
    public async Task<List<RefreshToken>> GetActiveRefreshTokensByUserIdAsync(
        int userId)
    {
        return await _context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();
    }
    #endregion

    #region [ AddUser ]
    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }
    #endregion

    #region [ AddRefreshToken ]
    public async Task AddRefreshTokenAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
    }
    #endregion

    #region [ AddPasswordResetCode ]
    public async Task AddPasswordResetCodeAsync(PasswordResetCode code)
    {
        await _context.PasswordResetCodes.AddAsync(code);
    }
    #endregion

    #region [ UpdateRefreshToken ]
    public void UpdateRefreshToken(RefreshToken token)
    {
        _context.RefreshTokens.Update(token);
    }
    #endregion

    #region [ UpdatePasswordResetCode ]
    public void UpdatePasswordResetCode(PasswordResetCode code)
    {
        _context.PasswordResetCodes.Update(code);
    }
    #endregion

    #region [ UpdateUser ]
    public void UpdateUser(User user)
    {
        _context.Users.Update(user);
    }
    #endregion

    #region [ Save ]
    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
    #endregion
}