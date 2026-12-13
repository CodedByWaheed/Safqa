using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Product;
using System.Data;

namespace SAFQA_DL.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public ProductRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<(IReadOnlyList<ProductDataModel> Items, long TotalCount)>
        GetActivePagedAsync(int? categoryId, string? search, int page, int pageSize)
    {
        var items = new List<ProductDataModel>();
        long totalCount;

        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.USP_Product_GetActivePaged", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value =
            (object?)categoryId ?? DBNull.Value;
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 150).Value =
            (object?)search ?? DBNull.Value;
        command.Parameters.Add("@Page", SqlDbType.Int).Value = page;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        await reader.ReadAsync();
        totalCount = reader.GetInt64(reader.GetOrdinal("TotalCount"));

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
            items.Add(MapProduct(reader));

        return (items, totalCount);
    }

    public async Task<ProductDataModel?> GetActiveByIdAsync(int productId)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.USP_Product_GetActiveById", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        return await reader.ReadAsync() ? MapProduct(reader) : null;
    }

    public async Task<int> CreateAsync(ProductCreateDataModel model)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.USP_Product_AdminCreate", connection);

        command.CommandType = CommandType.StoredProcedure;
        AddProductParameters(command, model);

        await connection.OpenAsync();

        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    public async Task UpdateAsync(ProductUpdateDataModel model)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "dbo.USP_Product_AdminUpdate", connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value =model.ProductId;

        AddProductParameters(command, model);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task SetImageAsync(int productId, string imageUrl)
    {
        await ExecuteProductCommand(
            "dbo.USP_Product_AdminSetImage",
            productId,
            ("@ImageUrl", SqlDbType.NVarChar, 500, imageUrl));
    }

    public async Task DeleteImageAsync(int productId)
    {
        await ExecuteProductCommand(
            "dbo.USP_Product_AdminDeleteImage", productId);
    }

    public async Task SetStatusAsync(int productId, bool isActive)
    {
        await ExecuteProductCommand(
            "dbo.USP_Product_AdminSetStatus",
            productId,
            ("@IsActive", SqlDbType.Bit, 0, isActive));
    }

    private async Task ExecuteProductCommand(
        string procedure,
        int productId,
        params (string Name, SqlDbType Type, int Size, object Value)[] parameters)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(procedure, connection);

        command.CommandType = CommandType.StoredProcedure;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        foreach (var p in parameters)
        {
            var parameter = p.Size > 0
                ? command.Parameters.Add(p.Name, p.Type, p.Size)
                : command.Parameters.Add(p.Name, p.Type);

            parameter.Value = p.Value;
        }

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    private static void AddProductParameters(
        SqlCommand command, ProductCreateDataModel model)
    {
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value =
            model.CategoryId;

        command.Parameters.Add("@UnitId", SqlDbType.Int).Value =
            model.UnitId;

        command.Parameters.Add("@ProductName", SqlDbType.NVarChar, 150).Value =
            model.ProductName;

        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value =
            (object?)model.Description ?? DBNull.Value;

        command.Parameters.Add("@ImageUrl" , SqlDbType.NVarChar, 1000).Value= (object?)model.URL ?? DBNull.Value;

        command.Parameters.Add("@MinimumQuantity", SqlDbType.Decimal).Value =
            model.MinimumQuantity;


        var min = command.Parameters.Add("@MinPrice", SqlDbType.Decimal);
        min.Precision = 12;
        min.Scale = 2;
        min.Value = (object?)model.MinPrice ?? DBNull.Value;

        var max = command.Parameters.Add("@MaxPrice", SqlDbType.Decimal);
        max.Precision = 12;
        max.Scale = 2;
        max.Value = (object?)model.MaxPrice ?? DBNull.Value;
    }

    private static ProductDataModel MapProduct(SqlDataReader reader)
    {
        return new ProductDataModel
        {
            ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
            CategoryId = reader.GetInt32(reader.GetOrdinal("CategoryId")),
            UnitId = reader.GetInt32(reader.GetOrdinal("UnitId")),
            ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
            Description = GetNullableString(reader, "Description"),
            ImageUrl = GetNullableString(reader, "ImageUrl"),
            MinimumQuantity = reader.GetDecimal(
                reader.GetOrdinal("MinimumQuantity")),
            MinPrice = GetNullableDecimal(reader, "MinPrice"),
            MaxPrice = GetNullableDecimal(reader, "MaxPrice"),
            UnitName = GetNullableString(reader, "UnitName"),
            UnitSymbol = GetNullableString(reader, "UnitSymbol")
        };
    }

    private static string? GetNullableString(SqlDataReader reader, string name)
    {
        int index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? null : reader.GetString(index);
    }

    private static decimal? GetNullableDecimal(SqlDataReader reader, string name)
    {
        int index = reader.GetOrdinal(name);
        return reader.IsDBNull(index) ? null : reader.GetDecimal(index);
    }
}