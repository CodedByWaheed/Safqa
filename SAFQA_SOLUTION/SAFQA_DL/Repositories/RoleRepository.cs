using Microsoft.Data.SqlClient;
using System.Data;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public RoleRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<RoleDataModel>> GetAllAsync()
    {
        var roles = new List<RoleDataModel>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Role_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            roles.Add(MapRole(reader));

        return roles;
    }

    public async Task<RoleDataModel?> GetByIdAsync(int roleId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Role_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var role = MapRole(reader);

        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
                role.Permissions.Add(MapPermission(reader));
        }

        return role;
    }

    public async Task<int> CreateAsync(
        string roleName,
        string? description)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Role_Create", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@RoleName", SqlDbType.NVarChar, 100)
            .Value = roleName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 300)
            .Value = (object?)description ?? DBNull.Value;

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(
        int roleId,
        string roleName,
        string? description)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Role_Update", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;

        command.Parameters.Add("@RoleName", SqlDbType.NVarChar, 100)
            .Value = roleName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 300)
            .Value = (object?)description ?? DBNull.Value;

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result) > 0;
    }

    public async Task AssignPermissionsAsync(
        int roleId,
        IEnumerable<int> permissionIds)
    {
        var table = new DataTable();
        table.Columns.Add("Id", typeof(int));

        foreach (var id in permissionIds.Distinct())
            table.Rows.Add(id);

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Role_AssignPermissions", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@RoleId", SqlDbType.Int).Value = roleId;

        var parameter = command.Parameters.Add(
            "@PermissionIds", SqlDbType.Structured);

        parameter.TypeName = "dbo.IntIdList";
        parameter.Value = table;

        await command.ExecuteNonQueryAsync();
    }

    private static RoleDataModel MapRole(SqlDataReader reader)
    {
        return new RoleDataModel
        {
            RoleId = reader.GetInt32(reader.GetOrdinal("RoleId")),
            RoleName = reader.GetString(reader.GetOrdinal("RoleName")),
            IsStaff = reader.GetBoolean(reader.GetOrdinal("IsStaff")),
            PermissionMask = reader.GetInt64(
                reader.GetOrdinal("PermissionMask")),
            Description = reader.IsDBNull(
                reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description"))
        };
    }

    private static PermissionDataModel MapPermission(SqlDataReader reader)
    {
        return new PermissionDataModel
        {
            PermissionId = reader.GetInt32(
                reader.GetOrdinal("PermissionId")),
            PermissionName = reader.GetString(
                reader.GetOrdinal("PermissionName")),
            BitValue = reader.GetInt64(reader.GetOrdinal("BitValue")),
            Description = reader.IsDBNull(
                reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description"))
        };
    }
}