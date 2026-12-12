using SAFQA_BL.Models.Auth;

namespace SAFQA_BL.Interfaces.Auth
{
    public interface IRefreshTokenService
    {
        Task<RefreshTokenResult> IssueAsync(int userId);

        Task<RefreshTokenResult?> RotateAsync(string refreshToken);

        Task<bool> RevokeAsync(string refreshToken, int userId);
    }
}