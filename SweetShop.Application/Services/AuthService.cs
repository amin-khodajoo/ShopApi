using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Resend;
using SweetShop.Application.Common;
using SweetShop.Application.Common.Settings;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.DTOs.User;
using SweetShop.Application.Interfaces.Repositories;
using SweetShop.Application.Interfaces.Services;
using SweetShop.Domain.Entities;
using SweetShop.Domain.Enums;

namespace SweetShop.Application.Services;

public class AuthService : IAuthService
{
    private readonly IAuthRepo _repo;
    private readonly JwtOptions _jwtOptions;
    private readonly ResendOptions _resendOptions;
    private readonly IResend _resend;

    #region [ Ctor ]
    public AuthService(
        IAuthRepo repo,
        IOptions<JwtOptions> jwtOptions,
        IOptions<ResendOptions> resendOptions,
        IResend resend)
    {
        _repo = repo;
        _jwtOptions = jwtOptions.Value;
        _resendOptions = resendOptions.Value;
        _resend = resend;
    }
    #endregion

    #region [ Register ]
    public async Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        if (await _repo.EmailExistsAsync(email))
            return ServiceResult<AuthResponseDto>.BadRequest("Email already exists.");

        var user = new User
        {
            FullName = dto.FullName.Trim(),
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.User
        };

        await _repo.AddUserAsync(user);
        await _repo.SaveAsync();

        var response = await GenerateAuthResponseAsync(user);
        return ServiceResult<AuthResponseDto>.Ok(response);
    }
    #endregion

    #region [ Login ]
    public async Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null ||
            !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
        {
            return ServiceResult<AuthResponseDto>.Unauthorized(
                "Invalid email or password.");
        }

        var response = await GenerateAuthResponseAsync(user);
        return ServiceResult<AuthResponseDto>.Ok(response);
    }
    #endregion

    #region [ Refresh Token ]
    public async Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(
        RefreshTokenDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var storedToken = await _repo.GetRefreshTokenAsync(hash);

        if (storedToken == null || !storedToken.IsActive)
            return ServiceResult<AuthResponseDto>.Unauthorized(
                "Invalid or expired refresh token.");

        storedToken.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(storedToken);

        var response = await GenerateAuthResponseAsync(storedToken.User);
        return ServiceResult<AuthResponseDto>.Ok(response);
    }
    #endregion

    #region [ Logout ]
    public async Task<ServiceResult> LogoutAsync(LogoutDto dto)
    {
        var hash = HashToken(dto.RefreshToken);

        var token = await _repo.GetRefreshTokenAsync(hash);

        if (token == null || !token.IsActive)
            return ServiceResult.NoContent();

        token.RevokedAt = DateTime.UtcNow;

        _repo.UpdateRefreshToken(token);

        await _repo.SaveAsync();

        return ServiceResult.NoContent();
    }
    #endregion

    #region [ Forgot Password ]
    public async Task<ServiceResult> ForgotPasswordAsync(ForgotPasswordDto dto)
    {
        const string successMessage = "If the account exists, a reset code has been sent.";

        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);
        // --------------------------------------------------------------------------------------------
        // Check if user exists, if not, we don't want to reveal that information for security reasons
        // --------------------------------------------------------------------------------------------
        if (user == null)
            return ServiceResult.Ok(successMessage);

        var now = DateTime.UtcNow;

        var latestCode = await _repo.GetLatestPasswordResetCodeAsync(
            user.Id);

        // --------------------------------------------------------------------------------------------
        // If a code was generated in the last 60 seconds, we don't generate a new one
        // --------------------------------------------------------------------------------------------
        if (latestCode != null &&
            latestCode.CreatedAt > now.AddSeconds(-60))
        {
            return ServiceResult.Ok(successMessage);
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
        await SendResetCodeEmailAsync(
            user.Email,
            user.FullName,
            code);

        return ServiceResult.Ok(successMessage);
    }
    #endregion

    #region [ Reset Password ]
    public async Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto)
    {
        var email = dto.Email.Trim().ToLowerInvariant();

        var user = await _repo.GetUserByEmailAsync(email);

        if (user == null)
            return ServiceResult.BadRequest(
                "Invalid or expired code.");

        var resetCode = await _repo.GetLatestPasswordResetCodeAsync(
            user.Id);

        if (resetCode == null)
            return ServiceResult.BadRequest(
                "Invalid or expired code.");

        var now = DateTime.UtcNow;

        if (resetCode.ExpiresAt <= now ||
            resetCode.FailedAttempts >= 5)
        {
            resetCode.UsedAt = now;

            _repo.UpdatePasswordResetCode(resetCode);

            await _repo.SaveAsync();

            return ServiceResult.BadRequest(
                "Invalid or expired code.");
        }

        if (!BCrypt.Net.BCrypt.Verify(dto.Code, resetCode.CodeHash))
        {
            resetCode.FailedAttempts++;

            if (resetCode.FailedAttempts >= 5)
                resetCode.UsedAt = now;

            _repo.UpdatePasswordResetCode(resetCode);

            await _repo.SaveAsync();

            return ServiceResult.BadRequest(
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

        return ServiceResult.Ok("Password changed successfully.");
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
