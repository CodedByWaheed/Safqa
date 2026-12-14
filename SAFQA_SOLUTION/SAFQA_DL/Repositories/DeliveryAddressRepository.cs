using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public class DeliveryAddressRepository : IDeliveryAddressRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public DeliveryAddressRepository(
        IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<DeliveryAddressModel?> GetByUserIdAsync(int userId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_DeliveryAddress_GetByUserId",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return MapAddress(reader);
    }

    public async Task<(DeliveryAddressModel Address, bool WasCreated)>
        UpsertAsync(int userId, DeliveryAddressModel address)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_DeliveryAddress_Upsert",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        command.Parameters.Add("@City", SqlDbType.NVarChar, 100)
            .Value = address.City;

        command.Parameters.Add("@Area", SqlDbType.NVarChar, 100)
            .Value = address.Area;

        command.Parameters.Add("@DetailedAddress", SqlDbType.NVarChar, 300)
            .Value = address.DetailedAddress;

        command.Parameters.Add("@AddressNotes", SqlDbType.NVarChar, 500)
            .Value = (object?)address.AddressNotes ?? DBNull.Value;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException(
                "Delivery address operation did not return an address.");

        var result = MapAddress(reader);

        var wasCreated = reader.GetBoolean(
            reader.GetOrdinal("WasCreated"));

        return (result, wasCreated);
    }

    private static DeliveryAddressModel MapAddress(SqlDataReader reader)
    {
        return new DeliveryAddressModel
        {
            AddressId = reader.GetInt32(
                reader.GetOrdinal("AddressId")),

            UserId = reader.GetInt32(
                reader.GetOrdinal("UserId")),

            City = reader.GetString(
                reader.GetOrdinal("City")),

            Area = reader.GetString(
                reader.GetOrdinal("Area")),

            DetailedAddress = reader.GetString(
                reader.GetOrdinal("DetailedAddress")),

            AddressNotes = reader["AddressNotes"] == DBNull.Value
                ? null
                : reader.GetString(
                    reader.GetOrdinal("AddressNotes"))
        };
    }
}