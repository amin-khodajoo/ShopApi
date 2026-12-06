using SweetShop.Application.Common;
using SweetShop.Application.DTOs.Auth;

namespace SweetShop.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthResponseDto>> RegisterAsync(RegisterDto dto);

    Task<ServiceResult<AuthResponseDto>> LoginAsync(LoginDto dto);

    Task<ServiceResult<AuthResponseDto>> RefreshTokenAsync(RefreshTokenDto dto);

    Task<ServiceResult> LogoutAsync(LogoutDto dto);

    Task<ServiceResult> ForgotPasswordAsync(ForgotPasswordDto dto);

    Task<ServiceResult> ResetPasswordAsync(ResetPasswordDto dto);
}
