using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BCrypt.Net;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ShopApi.DTOs.Auth;
using ShopApi.DTOs.User;
using ShopApi.Entities;
using ShopApi.Interfaces;
using ShopApi.Settings;

namespace ShopApi.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _repo;
    private readonly JwtOptions _jwtOptions;

    public AuthService(
        IAuthRepo repo,
        IOptions<JwtOptions> jwtOptions)
    {
        _repo = repo;
        _jwtOptions = jwtOptions.Value;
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
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = "user"
        };

        await _repo.AddUserAsync(user);

        await _repo.SaveAsync();

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException("Invalid email or password.");
        }

        return await CreateAuthResponseAsync(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenDto dto)
    {
        var tokenHash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(tokenHash);

        if (storedToken == null || !storedToken.IsActive)
            throw new UnauthorizedAccessException("Invalid refresh token.");

        // Revoke old refresh token
        storedToken.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(storedToken);

        // Issue new tokens
        return await CreateAuthResponseAsync(storedToken.User);
    }

    public async Task LogoutAsync(LogoutDto dto)
    {
        var tokenHash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(tokenHash);

        if (storedToken == null)
            return;

        if (storedToken.IsActive)
        {
            storedToken.RevokedAt = DateTime.UtcNow;

            _repo.UpdateRefreshToken(storedToken);

            await _repo.SaveAsync();
        }
    }

    private async Task<AuthResponseDto> CreateAuthResponseAsync(User user)
    {
        var now = DateTime.UtcNow;

        var accessTokenExpiresAt =
            now.AddMinutes(_jwtOptions.AccessTokenMinutes);

        var refreshTokenExpiresAt =
            now.AddDays(_jwtOptions.RefreshTokenDays);

        var accessToken = GenerateAccessToken(
            user,
            accessTokenExpiresAt
        );

        var refreshToken = GenerateRefreshToken();

        var refreshTokenEntity = new RefreshToken
        {
            TokenHash = HashToken(refreshToken),
            UserId = user.Id,
            CreatedAt = now,
            ExpiresAt = refreshTokenExpiresAt
        };

        await _repo.AddRefreshTokenAsync(refreshTokenEntity);

        await _repo.SaveAsync();

        return new AuthResponseDto
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            AccessTokenExpiresAt = accessTokenExpiresAt,
            RefreshTokenExpiresAt = refreshTokenExpiresAt,

            User = new UserDto
            {
                Id = user.Id,
                FullName = user.FullName,
                Email = user.Email,
                Role = user.Role
            }
        };
    }

    private string GenerateAccessToken(
        User user,
        DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role)
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SecretKey)
        );

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private string GenerateRefreshToken()
    {
        var randomBytes = RandomNumberGenerator.GetBytes(64);

        return Convert.ToBase64String(randomBytes);
    }

    private string HashToken(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token)
        );

        return Convert.ToHexString(bytes);
    }
}