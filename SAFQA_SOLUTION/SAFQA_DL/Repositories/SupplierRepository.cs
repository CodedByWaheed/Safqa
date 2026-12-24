using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public class SupplierRepository : ISupplierRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public SupplierRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<SupplierListResultModel> GetAllAsync(
        string? search,
        bool? isActive,
        int page,
        int pageSize)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Supplier_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@Search", SqlDbType.NVarChar, 150)
            .Value = (object?)search ?? DBNull.Value;

        command.Parameters.Add("@IsActive", SqlDbType.Bit)
            .Value = (object?)isActive ?? DBNull.Value;

        command.Parameters.Add("@Page", SqlDbType.Int).Value = page;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        var result = new SupplierListResultModel
        {
            Page = page,
            PageSize = pageSize
        };

        if (await reader.ReadAsync())
            result.TotalCount = reader.GetInt32(0);

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            result.Items.Add(MapSupplier(reader));
        }

        return result;
    }

    public async Task<SupplierModel?> GetByIdAsync(int supplierId)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Supplier_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@SupplierId", SqlDbType.Int)
            .Value = supplierId;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var supplier = MapSupplier(reader);

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            supplier.Contacts.Add(MapContact(reader));
        }

        return supplier;
    }

    public async Task<int> CreateAsync(SupplierModel supplier)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Supplier_Create", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        AddSupplierParameters(command, supplier);

        command.Parameters.Add("@ContactsJson", SqlDbType.NVarChar, -1)
            .Value = SerializeContacts(supplier.Contacts);

        await connection.OpenAsync();

        var result = await command.ExecuteScalarAsync();

        return Convert.ToInt32(result);
    }

    public async Task<bool> UpdateAsync(SupplierModel supplier)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Supplier_Update", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@SupplierId", SqlDbType.Int)
            .Value = supplier.SupplierId;

        AddSupplierParameters(command, supplier);

        command.Parameters.Add("@ContactsJson", SqlDbType.NVarChar, -1)
            .Value = SerializeContacts(supplier.Contacts);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return true;
    }

    public async Task<bool> UpdateStatusAsync(
        int supplierId,
        bool isActive)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Supplier_UpdateStatus", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@SupplierId", SqlDbType.Int)
            .Value = supplierId;

        command.Parameters.Add("@IsActive", SqlDbType.Bit)
            .Value = isActive;

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();

        return true;
    }

    private static void AddSupplierParameters(
        SqlCommand command,
        SupplierModel supplier)
    {
        command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 150)
            .Value = supplier.SupplierName;

        command.Parameters.Add("@Address", SqlDbType.NVarChar, 300)
            .Value = (object?)supplier.Address ?? DBNull.Value;

        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000)
            .Value = (object?)supplier.Notes ?? DBNull.Value;
    }

    private static string SerializeContacts(
        List<SupplierContactModel> contacts)
    {
        var payload = contacts.Select(c => new
        {
            contactName = c.ContactName,
            phone = c.Phone,
            isPrimary = c.IsPrimary,
            notes = c.Notes
        });

        return JsonSerializer.Serialize(payload);
    }

    private static SupplierModel MapSupplier(SqlDataReader reader)
    {
        return new SupplierModel
        {
            SupplierId = reader.GetInt32(reader.GetOrdinal("SupplierId")),
            SupplierName = reader.GetString(reader.GetOrdinal("SupplierName")),
            Address = reader["Address"] as string,
            Notes = reader["Notes"] as string,
            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    public async Task<(int UserId, int SupplierId)> CreateAccountAsync(UserDataModel user,SupplierModel supplier/*,string roleName*/)
    {
        await using var connection = _connectionFactory.CreateConnection();

        await using var command = new SqlCommand(
            "dbo.USP_Supplier_CreateAccount",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        // User parameters
        command.Parameters.Add("@FullName", SqlDbType.NVarChar, 150)
            .Value = user.FullName;

        command.Parameters.Add("@Email", SqlDbType.NVarChar, 254)
            .Value = user.Email;

        command.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255)
            .Value = user.PasswordHash;

        command.Parameters.Add("@Phone", SqlDbType.NVarChar, 20)
            .Value = (object?)user.Phone ?? DBNull.Value;

        command.Parameters.Add("@RoleId", SqlDbType.Int).Value = 1;

        // Supplier parameters
        command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 150)
            .Value = supplier.SupplierName;

        command.Parameters.Add("@Address", SqlDbType.NVarChar, 300)
            .Value = (object?)supplier.Address ?? DBNull.Value;

        command.Parameters.Add("@Notes", SqlDbType.NVarChar, 1000)
            .Value = (object?)supplier.Notes ?? DBNull.Value;

        command.Parameters.Add("@ContactsJson", SqlDbType.NVarChar, -1)
            .Value = SerializeContacts(supplier.Contacts);

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException(
                "Supplier account creation returned no result.");

        return (
            reader.GetInt32(reader.GetOrdinal("UserId")),
            reader.GetInt32(reader.GetOrdinal("SupplierId"))
        );
    }
    private static SupplierContactModel MapContact(SqlDataReader reader)
    {
        return new SupplierContactModel
        {
            ContactId = reader.GetInt32(reader.GetOrdinal("ContactId")),
            SupplierId = reader.GetInt32(reader.GetOrdinal("SupplierId")),
            ContactName = reader["ContactName"] as string,
            Phone = reader.GetString(reader.GetOrdinal("Phone")),
            IsPrimary = reader.GetBoolean(reader.GetOrdinal("IsPrimary")),
            Notes = reader["Notes"] as string
        };
    }
}