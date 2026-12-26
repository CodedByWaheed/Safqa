
using SAFQA_BL.DTOs.Auth;

namespace SAFQA_BL.Interface
{
    public interface IAuthService
    {
        Task<AuthResponse?> LoginAsync(LoginRequest dto);

        Task<AuthResponse?> LoginByPhoneAsync(PhoneLoginRequest dto);
        Task<AuthResponse?> RefreshTokenAsync(string refreshToken);

        Task<bool> LogoutAsync(string refreshToken, int userId);
    }
}