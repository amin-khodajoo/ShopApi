using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Net;
using BCrypt.Net;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Resend;
using ShopApi.DTOs.Auth;
using ShopApi.DTOs.User;
using ShopApi.Entities;
using ShopApi.Enums;
using ShopApi.Interfaces;
using ShopApi.Settings;

namespace ShopApi.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _repo;
    private readonly JwtOptions _jwtOptions;
    private readonly ResendOptions _resendOptions;
    private readonly IResend _resend;
    private readonly ILogger<AuthService> _logger;

    #region [ Ctor ]
    public AuthService(
        IAuthRepo repo,
        IOptions<JwtOptions> jwtOptions,
        IOptions<ResendOptions> resendOptions,
        IResend resend,
        ILogger<AuthService> logger)
    {
        _repo = repo;
        _jwtOptions = jwtOptions.Value;
        _resendOptions = resendOptions.Value;
        _resend = resend;
        _logger = logger;
    }
    #endregion

    #region [ Register ] 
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
            Role = UserRole.User
        };

        await _repo.AddUserAsync(user);
        await _repo.SaveAsync();

        return await GenerateAuthResponseAsync(user);
    }
    #endregion

    #region [ Login ]
    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        return await GenerateAuthResponseAsync(user);
    }
    #endregion

    #region [ Refresh Token ]
    public async Task<AuthResponseDto> RefreshTokenAsync(
        RefreshTokenDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(hash);

        if (storedToken == null || !storedToken.IsActive)
            throw new UnauthorizedAccessException(
                "Invalid or expired refresh token.");

        storedToken.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(storedToken);

        return await GenerateAuthResponseAsync(storedToken.User);
    }
    #endregion
    
    #region [ Logout ]
    public async Task LogoutAsync(LogoutDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var token = await _repo.GetRefreshTokenAsync(hash);

        if (token == null || !token.IsActive)
            return;

        token.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(token);

        await _repo.SaveAsync();
    }
    #endregion

    #region [ Forgot Password ]
    public async Task ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);
        // --------------------------------------------------------------------------------------------
        // Check if user exists, if not, we don't want to reveal that information for security reasons
        // --------------------------------------------------------------------------------------------
        if (user == null)
            return;

        var now = DateTime.UtcNow;

        var latestCode = await _repo.GetLatestPasswordResetCodeAsync(
            user.Id);

        // --------------------------------------------------------------------------------------------
        // If a code was generated in the last 60 seconds, we don't generate a new one
        // --------------------------------------------------------------------------------------------
        if (latestCode != null &&
            latestCode.CreatedAt > now.AddSeconds(-60))
        {
            return;
        }

        // --------------------------------------------------------------------------------------------
        // mark all old codes as used
        // --------------------------------------------------------------------------------------------
        var oldCodes = await _repo.GetUnusedPasswordResetCodesAsync(
            user.Id);

        foreach (var oldCode in oldCodes)
        {
            oldCode.UsedAt = now;

            _repo.UpdatePasswordResetCode(oldCode);
        }

        // --------------------------------------------------------------------------------------------
        // generate a new code
        // --------------------------------------------------------------------------------------------
        var code = RandomNumberGenerator
            .GetInt32(0, 1_000_000)
            .ToString("D6");

        var resetCode = new PasswordResetCode
        {
            UserId = user.Id,
            CodeHash = BCrypt.Net.BCrypt.HashPassword(code),
            CreatedAt = now,
            ExpiresAt = now.AddMinutes(5),
            FailedAttempts = 0
        };

        await _repo.AddPasswordResetCodeAsync(resetCode);

        await _repo.SaveAsync();

        // --------------------------------------------------------------------------------------------
        // send the code via email
        // --------------------------------------------------------------------------------------------
        try
        {
            await SendResetCodeEmailAsync(
                user.Email,
                user.FullName,
                code);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Failed to send password reset email to user {UserId}",
                user.Id);
        }
    }
    #endregion

    #region [ Reset Password ]
    public async Task ResetPasswordAsync(ResetPasswordDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null)
            throw new UnauthorizedAccessException(
                "Invalid or expired code.");

        var resetCode = await _repo.GetLatestPasswordResetCodeAsync(
            user.Id);

        if (resetCode == null)
            throw new UnauthorizedAccessException(
                "Invalid or expired code.");

        var now = DateTime.UtcNow;

        if (resetCode.ExpiresAt <= now ||
            resetCode.FailedAttempts >= 5)
        {
            resetCode.UsedAt = now;

            _repo.UpdatePasswordResetCode(resetCode);

            await _repo.SaveAsync();

            throw new UnauthorizedAccessException(
                "Invalid or expired code.");
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.Code, resetCode.CodeHash))
        {
            resetCode.FailedAttempts++;

            if (resetCode.FailedAttempts >= 5)
                resetCode.UsedAt = now;

            _repo.UpdatePasswordResetCode(resetCode);

            await _repo.SaveAsync();

            throw new UnauthorizedAccessException(
                "Invalid or expired code.");
        }

        // --------------------------------------------------------------------------------------------
        // change the password
        // --------------------------------------------------------------------------------------------
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);


        // --------------------------------------------------------------------------------------------
        // mark the code as used
        // --------------------------------------------------------------------------------------------
        resetCode.UsedAt = now;

        _repo.UpdateUser(user);

        _repo.UpdatePasswordResetCode(resetCode);

        // --------------------------------------------------------------------------------------------
        // revoke all active refresh tokens        
        // --------------------------------------------------------------------------------------------
        var refreshTokens = await _repo
            .GetActiveRefreshTokensByUserIdAsync(user.Id);

        foreach (var token in refreshTokens)
        {
            token.RevokedAt = now;

            _repo.UpdateRefreshToken(token);
        }

        await _repo.SaveAsync();
    }
    #endregion

    #region [ SendResetCodeEmail (private) ]
    private async Task SendResetCodeEmailAsync(
        string email,
        string fullName,
        string code)
    {
        var safeName = WebUtility.HtmlEncode(fullName);

        var message = new EmailMessage
        {
            From = _resendOptions.FromEmail,
            Subject = "ShopApi - Password Reset",
            HtmlBody = $"""
                <div style="font-family:Arial,sans-serif;max-width:500px;margin:auto;">
                    <h2>Password Reset</h2>

                    <p>Hello {safeName},</p>

                    <p>Your password reset code is:</p>

                    <h1 style="letter-spacing:8px;color:#2563eb;">
                        {code}
                    </h1>

                    <p>This code expires in 5 minutes.</p>

                    <p>If you did not request this, ignore this email.</p>
                </div>
                """
        };

        message.To.Add(email);

        await _resend.EmailSendAsync(message);
    }
    #endregion

    #region [ GenerateAuthResponseAsync (private) ]
    private async Task<AuthResponseDto> GenerateAuthResponseAsync(User user)
    {
        var now = DateTime.UtcNow;

        var accessExpires = now.AddMinutes(
            _jwtOptions.AccessTokenMinutes);

        var refreshExpires = now.AddDays(
            _jwtOptions.RefreshTokenDays);

        var accessToken = GenerateAccessToken(
            user,
            accessExpires);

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
    #endregion

    #region [ GenerateAccessToken (private) ]
    private string GenerateAccessToken(
        User user,
        DateTime expiresAt)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.FullName),
            new(ClaimTypes.Email, user.Email),
            new(
                ClaimTypes.Role,
                user.Role.ToString().ToLowerInvariant())
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(_jwtOptions.SecretKey));

        var credentials = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _jwtOptions.Issuer,
            audience: _jwtOptions.Audience,
            claims: claims,
            notBefore: DateTime.UtcNow,
            expires: expiresAt,
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
    #endregion
    
    #region [ GenerateRefreshToken (private) ]
    private static string GenerateRefreshToken()
    {
        return Convert.ToBase64String(
            RandomNumberGenerator.GetBytes(64));
    }
    #endregion

    #region [ HashToken (private) ]
    private static string HashToken(string token)
    {
        var bytes = SHA256.HashData(
            Encoding.UTF8.GetBytes(token));

        return Convert.ToHexString(bytes);
    }
    #endregion
}