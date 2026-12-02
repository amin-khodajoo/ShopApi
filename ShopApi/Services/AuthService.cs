using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShopApi.DTOs.Auth;
using ShopApi.DTOs.User;
using ShopApi.Entities;
using ShopApi.Enums;
using ShopApi.Interfaces;
using ShopApi.Settings;
using BCryptHasher = BCrypt.Net.BCrypt;

namespace ShopApi.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _repo;
    private readonly JwtOptions _options;

    public AuthService(
        IAuthRepo repo,
        IOptions<JwtOptions> options)
    {
        _repo = repo;
        _options = options.Value;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _repo.EmailExistsAsync(email))
            throw new InvalidOperationException("Email already exists.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCryptHasher.HashPassword(dto.Password),
            Role = UserRole.User
        };

        await _repo.AddUserAsync(user);
        await _repo.SaveAsync();

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null ||
            !BCryptHasher.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return await GenerateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(hash);

        if (storedToken == null || !storedToken.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid or expired refresh token.");

        // Revoke previous token
        storedToken.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(storedToken);

        // Generate new token pair
        return await GenerateAuthResponseAsync(storedToken.User);
    }

    public async Task LogoutAsync(LogoutDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(hash);

        if (storedToken == null)
            return;

        if (storedToken.IsActive)
        {
            storedToken.RevokedAt = DateTime.UtcNow;

            _repo.UpdateRefreshToken(storedToken);

            await _repo.SaveAsync();
        }
    }

    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var now = DateTime.UtcNow;

        var accessExpires = now.AddMinutes(_options.AccessTokenMinutes);

        var refreshExpires = now.AddDays(_options.RefreshTokenDays);

        var accessToken = GenerateAccessToken(user, accessExpires);

        var refreshToken = GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            TokenHash = HashToken(refreshToken),
            UserId = user.Id,
            CreatedAt = now,
            ExpiresAt = refreshExpires
        };

        await _repo.AddRefreshTokenAsync(refreshTokenEntity);

        await _repo.SaveAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessExpires,
            RefreshTokenExpiresAt = refreshExpires,

            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        };
    }

    private string GenerateAccessToken(User user, DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString().ToLowerInvariant())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_options.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            notBefore: nowUtc(),
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static DateTime nowUtc()
    {
        return DateTime.UtcNow;
    }

    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }

    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(bytes);
    }
}