using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using System.Data;

namespace SAFQA_DL.Repositories;

public class CategoryRepository : ICategoryRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CategoryRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<List<CategoryDataModel>> GetActiveAsync()
    {
        var categories = new List<CategoryDataModel>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(
            "USP_Category_GetActive", connection);

        command.CommandType = CommandType.StoredProcedure;

        await connection.OpenAsync();

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            categories.Add(MapCategory(reader));
        }

        return categories;
    }

    public async Task<int> CreateAsync(CategoryDataModel category)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(
            "USP_Category_Create", connection);

        command.CommandType = CommandType.StoredProcedure;

        AddCategoryParameters(command, category);

        await connection.OpenAsync();

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(CategoryDataModel category)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(
            "USP_Category_Update", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@CategoryId", SqlDbType.Int)
            .Value = category.CategoryId;

        AddCategoryParameters(command, category);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task UpdateStatusAsync(int categoryId, bool isActive)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = new SqlCommand(
            "USP_Category_UpdateStatus", connection);

        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add("@CategoryId", SqlDbType.Int)
            .Value = categoryId;

        command.Parameters.Add("@IsActive", SqlDbType.Bit)
            .Value = isActive;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    private static void AddCategoryParameters(
        SqlCommand command,
        CategoryDataModel category)
    {
        command.Parameters.Add("@ParentCategoryId", SqlDbType.Int)
            .Value = (object?)category.ParentCategoryId ?? DBNull.Value;

        command.Parameters.Add("@CategoryName", SqlDbType.NVarChar, 100)
            .Value = category.CategoryName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 500)
            .Value = (object?)category.Description ?? DBNull.Value;

        command.Parameters.Add("@SortOrder", SqlDbType.Int)
            .Value = category.SortOrder;
    }

    private static CategoryDataModel MapCategory(SqlDataReader reader)
    {
        return new CategoryDataModel
        {
            CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),

            ParentCategoryId = reader.IsDBNull(
                reader.GetOrdinal("ParentCategoryId"))
                ? null
                : reader.GetInt32(reader.GetOrdinal("ParentCategoryId")),

            CategoryName = reader.GetString(
                reader.GetOrdinal("CategoryName")),

            Description = reader.IsDBNull(
                reader.GetOrdinal("Description"))
                ? null
                : reader.GetString(reader.GetOrdinal("Description")),

            IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
            SortOrder = reader.GetInt32(reader.GetOrdinal("SortOrder")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }
}