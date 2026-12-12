using SAFQA_DL.Models;

namespace SAFQA_DL.Interfaces
{
    public interface IRefreshTokenRepository
    {
        Task<long> CreateAsync(RefreshTokenModel token);

        Task<RefreshTokenModel?> GetByHashAsync(string tokenHash);

        Task<bool> RotateAsync(
            long oldTokenId,
            RefreshTokenModel newToken);

        Task<bool> RevokeAsync(
            long tokenId,
            int userId);
    }
}