using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System.Data;

namespace SAFQA_DL.Repositories;

public class UnitRepository : IUnitRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public UnitRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<UnitDataModel>> GetActiveAsync()
    {
        var units = new List<UnitDataModel>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(
            "USP_Unit_GetActive", connection);

        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            units.Add(new UnitDataModel
            {
                UnitId = reader.GetInt32(reader.GetOrdinal("UnitId")),
                UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                UnitSymbol = reader.IsDBNull(reader.GetOrdinal("UnitSymbol"))
                    ? null
                    : reader.GetString(reader.GetOrdinal("UnitSymbol")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            });
        }

        return units;
    }
}