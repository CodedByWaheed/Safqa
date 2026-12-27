using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;

namespace SAFQA_DL.Repositories;

public sealed class ContactVerificationRepository : IContactVerificationRepository
{
    private readonly IDbConnectionFactory _factory;
    public ContactVerificationRepository(IDbConnectionFactory factory) => _factory = factory;

    public async Task<(string Status, string? Destination)> IssueAsync(
        int userId, string channel, byte[] hash, string ip)
    {
        await using var connection = _factory.CreateConnection();
        await using var command = Command("USP_Verification_Issue", connection, userId, channel, hash, ip);
        await connection.OpenAsync();
        await using var r = await command.ExecuteReaderAsync();
        await r.ReadAsync();
        return (r.GetString(0), r.IsDBNull(1) ? null : r.GetString(1));
    }

    public async Task<bool> ConfirmAsync(int userId, string channel, byte[] hash, string ip)
    {
        await using var connection = _factory.CreateConnection();
        await using var command = Command("USP_Verification_Confirm", connection, userId, channel, hash, ip);
        await connection.OpenAsync();
        return await command.ExecuteScalarAsync() is true;
    }

    private static SqlCommand Command(string name, SqlConnection connection,
        int userId, string channel, byte[] hash, string ip)
    {
        var command = new SqlCommand(name, connection) { CommandType = CommandType.StoredProcedure };
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@Channel", SqlDbType.NVarChar, 10).Value = channel;
        command.Parameters.Add("@OtpHash", SqlDbType.VarBinary, 32).Value = hash;
        command.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 45).Value = ip;
        return command;
    }
}