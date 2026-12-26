using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System.Data;
using System.Security.Cryptography;

namespace SAFQA_DL.Repositories;

public class PasswordChangeRepository : IPasswordChangeRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PasswordChangeRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // =========================================================
    // 1. Get verified channels
    // =========================================================

    public async Task<PasswordChangeChannelModel?> GetChannelsAsync(
        int userId)
    {
        const string sql = """
            SELECT
                Email,
                Phone,
                EmailVerifiedAt,
                PhoneVerifiedAt
            FROM dbo.Users
            WHERE UserId = @UserId
              AND IsActive = 1;
            """;

        await using var connection =
            _connectionFactory.CreateConnection();

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();

        await using var reader =
            await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new PasswordChangeChannelModel
        {
            Email = reader.IsDBNull(
                reader.GetOrdinal("Email"))
                ? null
                : reader.GetString(
                    reader.GetOrdinal("Email")),

            Phone = reader.IsDBNull(
                reader.GetOrdinal("Phone"))
                ? null
                : reader.GetString(
                    reader.GetOrdinal("Phone")),

            EmailVerified = !reader.IsDBNull(
                reader.GetOrdinal("EmailVerifiedAt")),

            PhoneVerified = !reader.IsDBNull(
                reader.GetOrdinal("PhoneVerifiedAt"))
        };
    }

    // =========================================================
    // 2. Get current password lock
    // =========================================================

    public async Task<int> GetPasswordLockRemainingSecondsAsync(
        int userId)
    {
        const string sql = """
            SELECT
                CASE
                    WHEN PasswordLockedUntil > SYSUTCDATETIME()
                    THEN DATEDIFF(
                        SECOND,
                        SYSUTCDATETIME(),
                        PasswordLockedUntil)
                    ELSE 0
                END
            FROM dbo.PasswordChangeOtps
            WHERE UserId = @UserId;
            """;

        await using var connection =
            _connectionFactory.CreateConnection();

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        return result == null || result == DBNull.Value
            ? 0
            : Math.Max(0, Convert.ToInt32(result));
    }

    // =========================================================
    // 3. Record current password failure
    // =========================================================

    public async Task<PasswordChangeResultModel>
        RecordPasswordFailureAsync(
            int userId,
            string ipAddress)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            await EnsureOtpRowAsync(
                connection,
                transaction,
                userId);

            const string updateSql = """
                UPDATE dbo.PasswordChangeOtps
                SET
                    PasswordFailureAttempts =
                        PasswordFailureAttempts + 1,

                    PasswordLockedUntil =
                        CASE
                            WHEN PasswordFailureAttempts + 1 >= 5
                            THEN DATEADD(
                                MINUTE,
                                15,
                                SYSUTCDATETIME())
                            ELSE PasswordLockedUntil
                        END,

                    UpdatedAt = SYSUTCDATETIME()
                WHERE UserId = @UserId;
                """;

            await using (var command =
                new SqlCommand(
                    updateSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                await command.ExecuteNonQueryAsync();
            }

            const string eventSql = """
                INSERT INTO dbo.PasswordChangeSecurityEvents
                (
                    UserId,
                    EventType,
                    IPAddress
                )
                VALUES
                (
                    @UserId,
                    'PasswordFailure',
                    @IPAddress
                );
                """;

            await using (var command =
                new SqlCommand(
                    eventSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                command.Parameters.Add(
                    "@IPAddress", SqlDbType.NVarChar, 45).Value =
                    ipAddress;

                await command.ExecuteNonQueryAsync();
            }

            const string resultSql = """
                SELECT
                    PasswordFailureAttempts,
                    CASE
                        WHEN PasswordLockedUntil > SYSUTCDATETIME()
                        THEN DATEDIFF(
                            SECOND,
                            SYSUTCDATETIME(),
                            PasswordLockedUntil)
                        ELSE 0
                    END AS RetryAfter
                FROM dbo.PasswordChangeOtps
                WHERE UserId = @UserId;
                """;

            int attempts;
            int retryAfter;

            await using (var command =
                new SqlCommand(
                    resultSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                await using var reader =
                    await command.ExecuteReaderAsync();

                await reader.ReadAsync();

                attempts = reader.GetInt32(
                    reader.GetOrdinal("PasswordFailureAttempts"));

                retryAfter = reader.GetInt32(
                    reader.GetOrdinal("RetryAfter"));
            }

            await transaction.CommitAsync();

            return new PasswordChangeResultModel
            {
                Success = false,
                Code = retryAfter > 0
                    ? "Locked"
                    : "InvalidCurrentPassword",
                RetryAfter = retryAfter
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // =========================================================
    // 4. Reset current password failures
    // =========================================================

    public async Task ResetPasswordFailuresAsync(int userId)
    {
        const string sql = """
            UPDATE dbo.PasswordChangeOtps
            SET
                PasswordFailureAttempts = 0,
                PasswordLockedUntil = NULL,
                UpdatedAt = SYSUTCDATETIME()
            WHERE UserId = @UserId;
            """;

        await using var connection =
            _connectionFactory.CreateConnection();

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    // =========================================================
    // 5. Reserve OTP atomically + rate limiting
    // =========================================================

    public async Task<PasswordChangeResultModel> ReserveOtpAsync(
        PasswordChangeOtpReservationModel reservation)
    {
        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            // Lock user row: serializes OTP requests for this user.
            const string userSql = """
                SELECT
                    EmailVerifiedAt,
                    PhoneVerifiedAt,
                    IsActive
                FROM dbo.Users WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @UserId;
                """;

            bool isActive;
            bool channelVerified;

            await using (var command =
                new SqlCommand(
                    userSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value =
                    reservation.UserId;

                await using var reader =
                    await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    await transaction.RollbackAsync();

                    return Failure("Unavailable");
                }

                isActive = reader.GetBoolean(
                    reader.GetOrdinal("IsActive"));

                channelVerified =
                    reservation.Channel == "Email"
                    ? !reader.IsDBNull(
                        reader.GetOrdinal("EmailVerifiedAt"))
                    : reservation.Channel == "Sms"
                        && !reader.IsDBNull(
                            reader.GetOrdinal("PhoneVerifiedAt"));
            }

            if (!isActive || !channelVerified)
            {
                await transaction.RollbackAsync();

                return Failure("Unavailable");
            }

            await EnsureOtpRowAsync(
                connection,
                transaction,
                reservation.UserId);

            // Lock OTP row.
            const string otpStateSql = """
                SELECT
                    LastSentAt,
                    PasswordLockedUntil,
                    OtpLockedUntil
                FROM dbo.PasswordChangeOtps
                    WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @UserId;
                """;

            DateTime? lastSentAt;
            DateTime? passwordLockedUntil;
            DateTime? otpLockedUntil;

            await using (var command =
                new SqlCommand(
                    otpStateSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value =
                    reservation.UserId;

                await using var reader =
                    await command.ExecuteReaderAsync();

                await reader.ReadAsync();

                lastSentAt = reader.IsDBNull(
                    reader.GetOrdinal("LastSentAt"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("LastSentAt"));

                passwordLockedUntil = reader.IsDBNull(
                    reader.GetOrdinal("PasswordLockedUntil"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("PasswordLockedUntil"));

                otpLockedUntil = reader.IsDBNull(
                    reader.GetOrdinal("OtpLockedUntil"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("OtpLockedUntil"));
            }

            var now = DateTime.UtcNow;

            if (passwordLockedUntil.HasValue &&
                passwordLockedUntil.Value > now)
            {
                await transaction.RollbackAsync();

                return Failure(
                    "Locked",
                    RemainingSeconds(passwordLockedUntil.Value, now));
            }

            if (otpLockedUntil.HasValue &&
                otpLockedUntil.Value > now)
            {
                await transaction.RollbackAsync();

                return Failure(
                    "Locked",
                    RemainingSeconds(otpLockedUntil.Value, now));
            }

            // Global cooldown across all channels and devices.
            if (lastSentAt.HasValue)
            {
                var cooldownEnd =
                    lastSentAt.Value.AddSeconds(60);

                if (cooldownEnd > now)
                {
                    await transaction.RollbackAsync();

                    return Failure(
                        "Cooldown",
                        RemainingSeconds(cooldownEnd, now));
                }
            }

            // User hourly and daily limits.
            var userHourlyCount = await CountEventsAsync(
                connection,
                transaction,
                "UserId = @UserId",
                reservation.UserId,
                reservation.IPAddress,
                DateTime.UtcNow.AddHours(-1));

            if (userHourlyCount >= 5)
            {
                await transaction.RollbackAsync();

                return Failure("UserHourlyLimit", 3600);
            }

            var userDailyCount = await CountEventsAsync(
                connection,
                transaction,
                "UserId = @UserId",
                reservation.UserId,
                reservation.IPAddress,
                DateTime.UtcNow.AddDays(-1));

            if (userDailyCount >= 10)
            {
                await transaction.RollbackAsync();

                return Failure("UserDailyLimit", 86400);
            }

            // IP hourly and daily limits.
            var ipHourlyCount = await CountEventsAsync(
                connection,
                transaction,
                "IPAddress = @IPAddress",
                reservation.UserId,
                reservation.IPAddress,
                DateTime.UtcNow.AddHours(-1));

            if (ipHourlyCount >= 20)
            {
                await transaction.RollbackAsync();

                return Failure("IpHourlyLimit", 3600);
            }

            var ipDailyCount = await CountEventsAsync(
                connection,
                transaction,
                "IPAddress = @IPAddress",
                reservation.UserId,
                reservation.IPAddress,
                DateTime.UtcNow.AddDays(-1));

            if (ipDailyCount >= 50)
            {
                await transaction.RollbackAsync();

                return Failure("IpDailyLimit", 86400);
            }

            // Replace previous OTP immediately.
            const string updateOtpSql = """
                UPDATE dbo.PasswordChangeOtps
                SET
                    OtpHash = @OtpHash,
                    Channel = @Channel,
                    CreatedAt = SYSUTCDATETIME(),
                    LastSentAt = SYSUTCDATETIME(),
                    ExpiresAt = @ExpiresAt,
                    WrongOtpAttempts = 0,
                    OtpLockedUntil = NULL,
                    ConsumedAt = NULL,
                    UpdatedAt = SYSUTCDATETIME()
                WHERE UserId = @UserId;
                """;

            await using (var command =
                new SqlCommand(
                    updateOtpSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@OtpHash", SqlDbType.VarBinary, 32).Value =
                    reservation.OtpHash;

                command.Parameters.Add(
                    "@Channel", SqlDbType.NVarChar, 10).Value =
                    reservation.Channel;

                command.Parameters.Add(
                    "@ExpiresAt", SqlDbType.DateTime2).Value =
                    reservation.ExpiresAt;

                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value =
                    reservation.UserId;

                await command.ExecuteNonQueryAsync();
            }

            await InsertEventAsync(
                connection,
                transaction,
                reservation.UserId,
                "OtpSent",
                reservation.IPAddress);

            await transaction.CommitAsync();

            return new PasswordChangeResultModel
            {
                Success = true,
                Code = "OtpReserved"
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // =========================================================
    // 6. Invalidate OTP after provider failure
    // =========================================================

    public async Task InvalidateOtpAsync(int userId)
    {
        const string sql = """
            UPDATE dbo.PasswordChangeOtps
            SET
                OtpHash = NULL,
                ExpiresAt = NULL,
                ConsumedAt = SYSUTCDATETIME(),
                UpdatedAt = SYSUTCDATETIME()
            WHERE UserId = @UserId
              AND ConsumedAt IS NULL;
            """;

        await using var connection =
            _connectionFactory.CreateConnection();

        await using var command =
            new SqlCommand(sql, connection);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    // =========================================================
    // 7. Complete password change atomically
    // =========================================================

    public async Task<PasswordChangeResultModel> CompleteAsync(
        int userId,
        byte[] candidateOtpHash,
        string newPasswordHash,
        string ipAddress)
    {
        if (candidateOtpHash == null ||
            candidateOtpHash.Length != 32)
        {
            return Failure("InvalidOtp");
        }

        await using var connection =
            _connectionFactory.CreateConnection();

        await connection.OpenAsync();

        await using var transaction =
            (SqlTransaction)await connection.BeginTransactionAsync(
                IsolationLevel.Serializable);

        try
        {
            // Lock OTP row so only one request can verify/consume it.
            const string selectOtpSql = """
                SELECT
                    OtpHash,
                    ExpiresAt,
                    ConsumedAt,
                    WrongOtpAttempts,
                    OtpLockedUntil
                FROM dbo.PasswordChangeOtps
                    WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @UserId;
                """;

            byte[]? storedHash = null;
            DateTime? expiresAt = null;
            DateTime? consumedAt = null;
            DateTime? otpLockedUntil = null;
            int wrongAttempts = 0;

            await using (var command =
                new SqlCommand(
                    selectOtpSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                await using var reader =
                    await command.ExecuteReaderAsync();

                if (!await reader.ReadAsync())
                {
                    await transaction.RollbackAsync();

                    return Failure("InvalidOtp");
                }

                storedHash = reader.IsDBNull(
                    reader.GetOrdinal("OtpHash"))
                    ? null
                    : (byte[])reader["OtpHash"];

                expiresAt = reader.IsDBNull(
                    reader.GetOrdinal("ExpiresAt"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("ExpiresAt"));

                consumedAt = reader.IsDBNull(
                    reader.GetOrdinal("ConsumedAt"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("ConsumedAt"));

                wrongAttempts = reader.GetInt32(
                    reader.GetOrdinal("WrongOtpAttempts"));

                otpLockedUntil = reader.IsDBNull(
                    reader.GetOrdinal("OtpLockedUntil"))
                    ? null
                    : reader.GetDateTime(
                        reader.GetOrdinal("OtpLockedUntil"));
            }

            var now = DateTime.UtcNow;

            if (storedHash == null ||
                expiresAt == null ||
                consumedAt != null ||
                expiresAt <= now ||
                wrongAttempts >= 5 ||
                (otpLockedUntil.HasValue &&
                 otpLockedUntil.Value > now))
            {
                await transaction.RollbackAsync();

                return Failure(
                    otpLockedUntil.HasValue &&
                    otpLockedUntil.Value > now
                        ? "Locked"
                        : "InvalidOtp",
                    otpLockedUntil.HasValue &&
                    otpLockedUntil.Value > now
                        ? RemainingSeconds(
                            otpLockedUntil.Value,
                            now)
                        : 0);
            }

            // Fixed-time comparison inside the SQL transaction.
            var isValid = CryptographicOperations.FixedTimeEquals(
                storedHash,
                candidateOtpHash);

            if (!isValid)
            {
                const string wrongOtpSql = """
                    UPDATE dbo.PasswordChangeOtps
                    SET
                        WrongOtpAttempts = WrongOtpAttempts + 1,

                        OtpLockedUntil =
                            CASE
                                WHEN WrongOtpAttempts + 1 >= 5
                                THEN DATEADD(
                                    MINUTE,
                                    15,
                                    SYSUTCDATETIME())
                                ELSE OtpLockedUntil
                            END,

                        UpdatedAt = SYSUTCDATETIME()
                    WHERE UserId = @UserId;
                    """;

                await using (var command =
                    new SqlCommand(
                        wrongOtpSql,
                        connection,
                        transaction))
                {
                    command.Parameters.Add(
                        "@UserId", SqlDbType.Int).Value = userId;

                    await command.ExecuteNonQueryAsync();
                }

                const string attemptsSql = """
                    SELECT
                        WrongOtpAttempts,
                        CASE
                            WHEN OtpLockedUntil > SYSUTCDATETIME()
                            THEN DATEDIFF(
                                SECOND,
                                SYSUTCDATETIME(),
                                OtpLockedUntil)
                            ELSE 0
                        END AS RetryAfter
                    FROM dbo.PasswordChangeOtps
                    WHERE UserId = @UserId;
                    """;

                int retryAfter;
                int attempts;

                await using (var command =
                    new SqlCommand(
                        attemptsSql,
                        connection,
                        transaction))
                {
                    command.Parameters.Add(
                        "@UserId", SqlDbType.Int).Value = userId;

                    await using var reader =
                        await command.ExecuteReaderAsync();

                    await reader.ReadAsync();

                    attempts = reader.GetInt32(
                        reader.GetOrdinal("WrongOtpAttempts"));

                    retryAfter = reader.GetInt32(
                        reader.GetOrdinal("RetryAfter"));
                }

                await InsertEventAsync(
                    connection,
                    transaction,
                    userId,
                    "OtpFailure",
                    ipAddress);

                await transaction.CommitAsync();

                return Failure(
                    retryAfter > 0 ? "Locked" : "InvalidOtp",
                    retryAfter);
            }

            // Ensure user is still active.
            const string updateUserSql = """
                UPDATE dbo.Users
                SET
                    PasswordHash = @PasswordHash,
                    SecurityStamp = NEWID()
                WHERE UserId = @UserId
                  AND IsActive = 1;
                """;

            int updatedUsers;

            await using (var command =
                new SqlCommand(
                    updateUserSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@PasswordHash", SqlDbType.NVarChar, 255).Value =
                    newPasswordHash;

                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                updatedUsers = await command.ExecuteNonQueryAsync();
            }

            if (updatedUsers == 0)
            {
                await transaction.RollbackAsync();

                return Failure("Unavailable");
            }

            // Consume OTP.
            const string consumeOtpSql = """
                UPDATE dbo.PasswordChangeOtps
                SET
                    OtpHash = NULL,
                    ExpiresAt = NULL,
                    ConsumedAt = SYSUTCDATETIME(),
                    WrongOtpAttempts = 0,
                    OtpLockedUntil = NULL,
                    PasswordFailureAttempts = 0,
                    PasswordLockedUntil = NULL,
                    UpdatedAt = SYSUTCDATETIME()
                WHERE UserId = @UserId
                  AND ConsumedAt IS NULL;
                """;

            await using (var command =
                new SqlCommand(
                    consumeOtpSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                var consumed = await command.ExecuteNonQueryAsync();

                if (consumed == 0)
                {
                    await transaction.RollbackAsync();

                    return Failure("InvalidOtp");
                }
            }

            // Revoke every refresh-token session.
            const string revokeTokensSql = """
                UPDATE dbo.RefreshTokens
                SET RevokedAt = SYSUTCDATETIME()
                WHERE UserId = @UserId
                  AND RevokedAt IS NULL;
                """;

            await using (var command =
                new SqlCommand(
                    revokeTokensSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                await command.ExecuteNonQueryAsync();
            }

            // Audit log: never store password, OTP, or hashes.
            const string auditSql = """
                INSERT INTO dbo.UserActivityLogs
                (
                    UserId,
                    ActionType,
                    EntityType,
                    EntityId,
                    Details,
                    IPAddress,
                    CreatedAt
                )
                VALUES
                (
                    @UserId,
                    'PasswordChanged',
                    'User',
                    @UserId,
                    'Password changed successfully. All refresh tokens revoked.',
                    @IPAddress,
                    SYSUTCDATETIME()
                );
                """;

            await using (var command =
                new SqlCommand(
                    auditSql,
                    connection,
                    transaction))
            {
                command.Parameters.Add(
                    "@UserId", SqlDbType.Int).Value = userId;

                command.Parameters.Add(
                    "@IPAddress", SqlDbType.NVarChar, 45).Value =
                    ipAddress;

                await command.ExecuteNonQueryAsync();
            }

            await InsertEventAsync(
                connection,
                transaction,
                userId,
                "PasswordChanged",
                ipAddress);

            await transaction.CommitAsync();

            return new PasswordChangeResultModel
            {
                Success = true,
                Code = "Success"
            };
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    // =========================================================
    // Private helpers
    // =========================================================

    private static async Task EnsureOtpRowAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int userId)
    {
        const string sql = """
            IF NOT EXISTS
            (
                SELECT 1
                FROM dbo.PasswordChangeOtps
                    WITH (UPDLOCK, HOLDLOCK)
                WHERE UserId = @UserId
            )
            BEGIN
                INSERT INTO dbo.PasswordChangeOtps(UserId)
                VALUES (@UserId);
            END;
            """;

        await using var command =
            new SqlCommand(sql, connection, transaction);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        await command.ExecuteNonQueryAsync();
    }

    private static async Task<int> CountEventsAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        string filter,
        int userId,
        string ipAddress,
        DateTime since)
    {
        // filter is selected only from fixed internal strings above.
        var sql = $"""
            SELECT COUNT(*)
            FROM dbo.PasswordChangeSecurityEvents
            WHERE EventType = 'OtpSent'
              AND CreatedAt >= @Since
              AND {filter};
            """;

        await using var command =
            new SqlCommand(sql, connection, transaction);

        command.Parameters.Add(
            "@Since", SqlDbType.DateTime2).Value = since;

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        command.Parameters.Add(
            "@IPAddress", SqlDbType.NVarChar, 45).Value =
            ipAddress;

        return Convert.ToInt32(
            await command.ExecuteScalarAsync());
    }

    private static async Task InsertEventAsync(
        SqlConnection connection,
        SqlTransaction transaction,
        int userId,
        string eventType,
        string ipAddress)
    {
        const string sql = """
            INSERT INTO dbo.PasswordChangeSecurityEvents
            (
                UserId,
                EventType,
                IPAddress
            )
            VALUES
            (
                @UserId,
                @EventType,
                @IPAddress
            );
            """;

        await using var command =
            new SqlCommand(sql, connection, transaction);

        command.Parameters.Add(
            "@UserId", SqlDbType.Int).Value = userId;

        command.Parameters.Add(
            "@EventType", SqlDbType.NVarChar, 30).Value =
            eventType;

        command.Parameters.Add(
            "@IPAddress", SqlDbType.NVarChar, 45).Value =
            ipAddress;

        await command.ExecuteNonQueryAsync();
    }

    private static PasswordChangeResultModel Failure(
        string code,
        int retryAfter = 0)
    {
        return new PasswordChangeResultModel
        {
            Success = false,
            Code = code,
            RetryAfter = retryAfter
        };
    }

    private static int RemainingSeconds(
        DateTime end,
        DateTime now)
    {
        return Math.Max(
            1,
            (int)Math.Ceiling((end - now).TotalSeconds));
    }
}