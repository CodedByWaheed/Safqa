
using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Models.Auth;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System.Security.Cryptography;
using System.Text;

namespace SAFQA_BL.Services.Auth
{
    public class RefreshTokenService : IRefreshTokenService
    {
        private readonly IRefreshTokenRepository _refreshTokenRepository;

        private static readonly TimeSpan TokenLifetime = TimeSpan.FromDays(7);

        public RefreshTokenService(IRefreshTokenRepository refreshTokenRepository)
        {
            _refreshTokenRepository = refreshTokenRepository;
        }

        public async Task<RefreshTokenResult> IssueAsync(int userId)
        {
            var rawToken = GenerateRefreshToken();

            var expiresAt = DateTime.UtcNow.Add(TokenLifetime);

            var tokenModel = new RefreshTokenModel
            {
                UserId = userId,
                TokenHash = HashToken(rawToken),
                ExpiresAt = expiresAt
            };
            try
            {

                await _refreshTokenRepository.CreateAsync(tokenModel);

                return new RefreshTokenResult
                {
                    UserId = userId,
                    RefreshToken = rawToken,
                    ExpiresAt = expiresAt
                };
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        public async Task<RefreshTokenResult?> RotateAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return null;

            var tokenHash = HashToken(refreshToken);

            var existingToken =
                await _refreshTokenRepository.GetByHashAsync(tokenHash);

            if (existingToken == null)
                return null;

            if (existingToken.RevokedAt.HasValue ||
                existingToken.ExpiresAt <= DateTime.UtcNow)
            {
                return null;
            }

            var newRawToken = GenerateRefreshToken();

            var newExpiresAt = DateTime.UtcNow.Add(TokenLifetime);

            var newToken = new RefreshTokenModel
            {
                UserId = existingToken.UserId,
                TokenHash = HashToken(newRawToken),
                ExpiresAt = newExpiresAt
            };
            try
            {

            var rotated = await _refreshTokenRepository.RotateAsync(
                existingToken.RefreshTokenId,
                newToken);
            if (!rotated)
                return null;
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }


            return new RefreshTokenResult
            {
                UserId = existingToken.UserId,
                RefreshToken = newRawToken,
                ExpiresAt = newExpiresAt
            };
        }

        public async Task<bool> RevokeAsync(string refreshToken,int userId)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return false;

            var tokenHash = HashToken(refreshToken);

            var existingToken =
                await _refreshTokenRepository.GetByHashAsync(tokenHash);

            if (existingToken == null)
                return false;

            if (existingToken.UserId != userId)
                return false;

            if (existingToken.RevokedAt.HasValue)
                return false;
            try
            {
                return await _refreshTokenRepository.RevokeAsync(
                    existingToken.RefreshTokenId,
                    userId);

            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        private static string GenerateRefreshToken()
        {
            var randomBytes = RandomNumberGenerator.GetBytes(32);

            return Convert.ToBase64String(randomBytes)
                .Replace("+", "-")
                .Replace("/", "_")
                .Replace("=", "");
        }

        private static string HashToken(string token)
        {
            var tokenBytes = Encoding.UTF8.GetBytes(token);

            var hashBytes = SHA256.HashData(tokenBytes);

            return Convert.ToHexString(hashBytes);
        }
    }
}
