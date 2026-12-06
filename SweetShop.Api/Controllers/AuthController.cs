using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SweetShop.Application.DTOs.Auth;
using SweetShop.Application.Interfaces.Services;

namespace SweetShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;

    #region [ Ctor ]
    public AuthController(IAuthService service)
    {
        _service = service;
    }
    #endregion

    #region [ Register ]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var result = await _service.RegisterAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Login ]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var result = await _service.LoginAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Refresh Token ]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
    {
        var result = await _service.RefreshTokenAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Logout ]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutDto dto)
    {
        var result = await _service.LogoutAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Forgot Password ]
    [EnableRateLimiting("password-reset")]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordDto dto)
    {
        var result = await _service.ForgotPasswordAsync(dto);

        return result.ToActionResult();
    }
    #endregion

    #region [ Reset Password ]
    [EnableRateLimiting("password-reset")]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordDto dto)
    {
        var result = await _service.ResetPasswordAsync(dto);

        return result.ToActionResult();
    }
    #endregion
}
