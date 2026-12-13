using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Cart;

namespace SAFQA_DL.Repositories;

public class CartRepository : ICartRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public CartRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<CartModel> GetByUserIdAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Cart_GetByUserId",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException("Cart was not returned.");

        var cart = new CartModel
        {
            CartId = reader.GetInt32(reader.GetOrdinal("CartId")),
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
        };

        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                cart.Items.Add(new CartItemModel
                {
                    CartItemId = reader.GetInt32(reader.GetOrdinal("CartItemId")),
                    CartId = reader.GetInt32(reader.GetOrdinal("CartId")),
                    ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),

                    ProductName = reader.GetString(reader.GetOrdinal("ProductName")),

                    ImageUrl = reader.IsDBNull(reader.GetOrdinal("ImageUrl"))
                        ? null
                        : reader.GetString(reader.GetOrdinal("ImageUrl")),

                    MinimumQuantity = reader.GetDecimal(
                        reader.GetOrdinal("MinimumQuantity")),

                    MinPrice = reader.IsDBNull(reader.GetOrdinal("MinPrice"))
                        ? null
                        : reader.GetDecimal(reader.GetOrdinal("MinPrice")),

                    MaxPrice = reader.IsDBNull(reader.GetOrdinal("MaxPrice"))
                        ? null
                        : reader.GetDecimal(reader.GetOrdinal("MaxPrice")),

                    Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),

                    UnitId = reader.GetInt32(reader.GetOrdinal("UnitId")),
                    UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                    UnitSymbol = reader.GetString(reader.GetOrdinal("UnitSymbol")),

                    IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),

                    CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                    UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))
                        ? null
                        : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                });
            }
        }

        return cart;
    }

    public async Task<bool> AddItemAsync(
        int userId,
        int productId,
        decimal quantity)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Cart_AddItem",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        var quantityParameter = command.Parameters.Add(
            "@Quantity",
            SqlDbType.Decimal);

        quantityParameter.Precision = 10;
        quantityParameter.Scale = 2;
        quantityParameter.Value = quantity;

        var wasCreatedParameter = command.Parameters.Add(
            "@WasCreated",
            SqlDbType.Bit);

        wasCreatedParameter.Direction = ParameterDirection.Output;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();

        return (bool)wasCreatedParameter.Value;
    }

    public async Task UpdateItemQuantityAsync(
        int userId,
        int productId,
        decimal quantity)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Cart_UpdateItemQuantity",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        AddQuantityParameter(command, quantity);

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task RemoveItemAsync(int userId, int productId)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Cart_RemoveItem",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
        command.Parameters.Add("@ProductId", SqlDbType.Int).Value = productId;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public async Task ClearAsync(int userId)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "dbo.USP_Cart_Clear",
            connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    private static void AddQuantityParameter(
        SqlCommand command,
        decimal quantity)
    {
        var parameter = command.Parameters.Add(
            "@Quantity",
            SqlDbType.Decimal);

        parameter.Precision = 10;
        parameter.Scale = 2;
        parameter.Value = quantity;
    }
}