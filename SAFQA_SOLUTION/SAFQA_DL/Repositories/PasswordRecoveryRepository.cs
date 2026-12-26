// SAFQA_DL/Repositories/PasswordRecoveryRepository.cs
using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public sealed class PasswordRecoveryRepository : IPasswordRecoveryRepository, IRecoveryQueueRepository
{
    private readonly IDbConnectionFactory _factory;
    public PasswordRecoveryRepository(IDbConnectionFactory factory) => _factory = factory;

    public Task EnqueueAsync(byte[] accountKey, string email, string channel, string ip) =>
        ScalarAsync("USP_PasswordRecovery_Enqueue", Key(accountKey), Text("@Email", email, 254), Text("@Channel", channel, 10), Ip(ip));

    public async Task<bool> VerifyOtpAsync(int? userId, byte[] accountKey, byte[] otpHash, string ip) =>
        await ScalarAsync("USP_PasswordRecovery_VerifyOtp",Int("@UserId", userId), Key(accountKey), Hash(otpHash), Ip(ip)) is true;

    public async Task<bool> ResetAsync(int userId, byte[] otpHash, string newPasswordHash, string ip) =>
        await ScalarAsync("USP_PasswordRecovery_Reset",Int("@UserId", userId), Hash(otpHash),Text("@NewPasswordHash", newPasswordHash, 255), Ip(ip)) is true;

    public async Task<bool> IssueOtpAsync(long queueId, int userId, byte[] accountKey, string channel, byte[] otpHash) =>
        await ScalarAsync("USP_PasswordRecovery_IssueOtp",Long("@QueueId", queueId), Int("@UserId", userId), Key(accountKey),Text("@Channel", channel, 10), Hash(otpHash)) is true;

    public Task MarkProcessedAsync(long queueId) => ScalarAsync("USP_PasswordRecovery_MarkProcessed", Long("@QueueId", queueId));

    public async Task<RecoveryMessage?> ClaimAsync()
    {
        await using var connection = _factory.CreateConnection();
        await using var command = new SqlCommand("USP_PasswordRecovery_Claim", connection)
        { CommandType = CommandType.StoredProcedure };
        await connection.OpenAsync();
        await using var r = await command.ExecuteReaderAsync();
        if (!await r.ReadAsync()) return null;

        return new RecoveryMessage(
            r.GetInt64(0), r.GetString(1),
            r.IsDBNull(2) ? null : (byte[])r[2],
            r.IsDBNull(3) ? null : r.GetString(3),
            r.IsDBNull(4) ? null : r.GetInt32(4),
            r.GetString(5),
            DateTime.SpecifyKind(r.GetDateTime(6), DateTimeKind.Utc));
    }

    private async Task<object?> ScalarAsync(string procedure, params SqlParameter[] parameters)
    {
        await using var connection = _factory.CreateConnection();
        await using var command = new SqlCommand(procedure, connection)
        { CommandType = CommandType.StoredProcedure };
        command.Parameters.AddRange(parameters);
        await connection.OpenAsync();
        return await command.ExecuteScalarAsync();
    }

    private static SqlParameter Int(string n, int? v) => new(n, SqlDbType.Int) { Value = (object?)v ?? DBNull.Value };
    private static SqlParameter Long(string n, long v) => new(n, SqlDbType.BigInt) { Value = v };
    private static SqlParameter Text(string n, string v, int size) => new(n, SqlDbType.NVarChar, size) { Value = v };
    private static SqlParameter Ip(string ip) => Text("@IPAddress", ip, 45);
    private static SqlParameter Key(byte[] k) => new("@AccountKey", SqlDbType.VarBinary, 32) { Value = k };
    private static SqlParameter Hash(byte[] h) => Text("@TokenHash", Convert.ToHexString(h), 500);
}