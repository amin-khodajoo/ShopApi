using Microsoft.EntityFrameworkCore;
using ShopApi.Data;
using ShopApi.Entities;
using ShopApi.Interfaces;

namespace ShopApi.Repositories;

public class AuthRepo : IAuthRepo
{
    private readonly AppDbContext _context;

    public AuthRepo(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetUserByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email);
    }

    public async Task<RefreshToken?> GetRefreshTokenAsync(string tokenHash)
    {
        return await _context.RefreshTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);
    }

    public async Task<PasswordResetCode?> GetLatestPasswordResetCodeAsync(
        int userId)
    {
        return await _context.PasswordResetCodes
            .Where(p => p.UserId == userId && p.UsedAt == null)
            .OrderByDescending(p => p.CreatedAt)
            .FirstOrDefaultAsync();
    }

    public async Task<List<PasswordResetCode>> GetUnusedPasswordResetCodesAsync(
        int userId)
    {
        return await _context.PasswordResetCodes
            .Where(p => p.UserId == userId && p.UsedAt == null)
            .ToListAsync();
    }

    public async Task<List<RefreshToken>> GetActiveRefreshTokensByUserIdAsync(
        int userId)
    {
        return await _context.RefreshTokens
            .Where(t => t.UserId == userId && t.RevokedAt == null)
            .ToListAsync();
    }

    public async Task AddUserAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task AddRefreshTokenAsync(RefreshToken token)
    {
        await _context.RefreshTokens.AddAsync(token);
    }

    public async Task AddPasswordResetCodeAsync(PasswordResetCode code)
    {
        await _context.PasswordResetCodes.AddAsync(code);
    }

    public void UpdateRefreshToken(RefreshToken token)
    {
        _context.RefreshTokens.Update(token);
    }

    public void UpdatePasswordResetCode(PasswordResetCode code)
    {
        _context.PasswordResetCodes.Update(code);
    }

    public void UpdateUser(User user)
    {
        _context.Users.Update(user);
    }

    public async Task SaveAsync()
    {
        await _context.SaveChangesAsync();
    }
}