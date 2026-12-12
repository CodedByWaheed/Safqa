using Microsoft.Data.SqlClient;
using System.Data;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public class PermissionRepository : IPermissionRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public PermissionRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<PermissionDataModel>> GetAllAsync()
    {
        var permissions = new List<PermissionDataModel>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Permission_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            permissions.Add(new PermissionDataModel
            {
                PermissionId = reader.GetInt32(
                    reader.GetOrdinal("PermissionId")),
                PermissionName = reader.GetString(
                    reader.GetOrdinal("PermissionName")),
                BitValue = reader.GetInt64(
                    reader.GetOrdinal("BitValue")),
                Description = reader.IsDBNull(
                    reader.GetOrdinal("Description"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("Description"))
            });
        }

        return permissions;
    }

    public async Task<int> CreateAsync(
        string permissionName,
        string? description)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Permission_Create", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@PermissionName", SqlDbType.NVarChar, 100)
            .Value = permissionName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 300)
            .Value = (object?)description ?? DBNull.Value;

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(
        int permissionId,
        string permissionName,
        string? description)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Permission_Update", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@PermissionId", SqlDbType.Int).Value =
            permissionId;

        command.Parameters.Add("@PermissionName", SqlDbType.NVarChar, 100)
            .Value = permissionName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 300)
            .Value = (object?)description ?? DBNull.Value;

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result) > 0;
    }
}