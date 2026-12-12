
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System.Data;

namespace SAFQA_DL.Repositories
{
    public class RefreshTokenRepository : IRefreshTokenRepository
    {
        private readonly IDbConnectionFactory _connectionFactory;

        public RefreshTokenRepository(IDbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<long> CreateAsync(RefreshTokenModel token)
        {
            const string sql = "USP_RefreshToken_Create";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                token.UserId;

            command.Parameters.Add("@TokenHash", SqlDbType.NVarChar, 500).Value =
                token.TokenHash;

            command.Parameters.Add("@ExpiresAt", SqlDbType.DateTime2).Value =
                token.ExpiresAt;

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt64(result);
        }

        public async Task<RefreshTokenModel?> GetByHashAsync(string tokenHash)
        {
            const string sql = "USP_RefreshToken_GetByHash";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@TokenHash", SqlDbType.NVarChar, 500).Value =
                tokenHash;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            return await reader.ReadAsync()
                ? MapRefreshToken(reader)
                : null;
        }

        public async Task<bool> RotateAsync(
            long oldTokenId,
            RefreshTokenModel newToken)
        {
            const string sql = "USP_RefreshToken_Rotate";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@OldTokenId", SqlDbType.BigInt).Value =
                oldTokenId;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                newToken.UserId;

            command.Parameters.Add("@NewTokenHash", SqlDbType.NVarChar, 500).Value =
                newToken.TokenHash;

            command.Parameters.Add("@NewExpiresAt", SqlDbType.DateTime2).Value =
                newToken.ExpiresAt;

            await connection.OpenAsync();

            await using var reader = await command.ExecuteReaderAsync();

            if (!await reader.ReadAsync())
                return false;

            return reader.GetBoolean(reader.GetOrdinal("Success"));
        }

        public async Task<bool> RevokeAsync(long tokenId, int userId)
        {
            const string sql = "USP_RefreshToken_Revoke";

            await using var connection = _connectionFactory.CreateConnection();
            await using var command = new SqlCommand(sql, connection);

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add("@RefreshTokenId", SqlDbType.BigInt).Value =
                tokenId;

            command.Parameters.Add("@UserId", SqlDbType.Int).Value =
                userId;

            await connection.OpenAsync();

            var result = await command.ExecuteScalarAsync();

            return Convert.ToInt32(result) > 0;
        }

        private static RefreshTokenModel MapRefreshToken(SqlDataReader reader)
        {
            return new RefreshTokenModel
            {
                RefreshTokenId = reader.GetInt64(
                    reader.GetOrdinal("RefreshTokenId")),

                UserId = reader.GetInt32(
                    reader.GetOrdinal("UserId")),

                TokenHash = reader.GetString(
                    reader.GetOrdinal("TokenHash")),

                ExpiresAt = reader.GetDateTime(
                    reader.GetOrdinal("ExpiresAt")),

                RevokedAt = reader.IsDBNull(
                    reader.GetOrdinal("RevokedAt"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("RevokedAt")),

                ReplacedByTokenId = reader.IsDBNull(
                    reader.GetOrdinal("ReplacedByTokenId"))
                    ? null
                    : reader.GetInt64(
                        reader.GetOrdinal("ReplacedByTokenId")),

                CreatedAt = reader.GetDateTime(
                    reader.GetOrdinal("CreatedAt"))
            };
        }
    }
}
