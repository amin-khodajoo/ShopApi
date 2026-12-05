using Microsoft.AspNetCore.Mvc;
using ShopApi.DTOs.Auth;
using ShopApi.Interfaces;
using Microsoft.AspNetCore.RateLimiting;

namespace ShopApi.Controllers;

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
        try
        {
            var result = await _service.RegisterAsync(dto);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    #endregion

    #region [ Login ]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        try
        {
            var result = await _service.LoginAsync(dto);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
    #endregion

    #region [ Refresh Token ]
    [HttpPost("refresh-token")]
    public async Task<IActionResult> RefreshToken(RefreshTokenDto dto)
    {
        try
        {
            var result = await _service.RefreshTokenAsync(dto);

            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }
    #endregion
    
    #region [ Logout ]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutDto dto)
    {
        await _service.LogoutAsync(dto);

        return NoContent();
    }
    #endregion

    #region [ Forgot Password ]
    [EnableRateLimiting("password-reset")]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword(
        ForgotPasswordDto dto)
    {
        await _service.ForgotPasswordAsync(dto);

        return Ok(new
        {
            message = "If the account exists, a reset code has been sent."
        });
    }
    #endregion

    #region [ Reset Password ]
    [EnableRateLimiting("password-reset")]
    [HttpPost("reset-password")]
    public async Task<IActionResult> ResetPassword(
        ResetPasswordDto dto)
    {
        try
        {
            await _service.ResetPasswordAsync(dto);

            return Ok(new
            {
                message = "Password changed successfully."
            });
        }
        catch (UnauthorizedAccessException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    #endregion
}