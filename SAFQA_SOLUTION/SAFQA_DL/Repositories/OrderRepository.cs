using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_DL.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrderRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<CreateOrderResultModel> CreateOrderAsync(
        int userId,
        string? customerNotes)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Order_CreateFromCart", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        command.Parameters.Add("@CustomerNotes", SqlDbType.NVarChar, 500)
            .Value = (object?)customerNotes ?? DBNull.Value;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException(
                "Order creation did not return an order.");

        return new CreateOrderResultModel
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
            OrderStatus = reader.GetByte(reader.GetOrdinal("OrderStatus")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

    public async Task<(List<OrderListItemModel> Items, int TotalOrders)>
        GetOrdersAsync(int userId, byte? status, int page, int pageSize)
    {
        var items = new List<OrderListItemModel>();
        var totalOrders = 0;

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Order_GetAllByUser", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        command.Parameters.Add("@Status", SqlDbType.TinyInt)
            .Value = (object?)status ?? DBNull.Value;

        command.Parameters.Add("@Page", SqlDbType.Int).Value = page;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;

        await using var reader = await command.ExecuteReaderAsync();

        // Result set 1: total matching orders.
        if (await reader.ReadAsync())
            totalOrders = reader.GetInt32(
                reader.GetOrdinal("TotalOrders"));

        // Result set 2: paginated orders.
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                items.Add(new OrderListItemModel
                {
                    OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                    OrderNumber = reader.GetString(
                        reader.GetOrdinal("OrderNumber")),
                    OrderStatus = reader.GetByte(
                        reader.GetOrdinal("OrderStatus")),
                    CreatedAt = reader.GetDateTime(
                        reader.GetOrdinal("CreatedAt")),
                    ItemsCount = reader.GetInt32(
                        reader.GetOrdinal("ItemsCount"))
                });
            }
        }

        return (items, totalOrders);
    }

    public async Task<OrderModel?> GetOrderByIdAsync(
        int orderId,
        int userId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Order_GetById", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var order = new OrderModel
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            OrderNumber = reader.GetString(
                reader.GetOrdinal("OrderNumber")),
            OrderStatus = reader.GetByte(
                reader.GetOrdinal("OrderStatus")),

            CustomerNotes = reader["CustomerNotes"] as string,

            DeliveryCity = reader.GetString(
                reader.GetOrdinal("DeliveryCity")),
            DeliveryArea = reader.GetString(
                reader.GetOrdinal("DeliveryArea")),
            DeliveryAddress = reader.GetString(
                reader.GetOrdinal("DeliveryAddress")),
            DeliveryNotes = reader["DeliveryNotes"] as string,

            RequiredAdvanceAmount = reader.GetDecimal(
                reader.GetOrdinal("RequiredAdvanceAmount")),

            CreatedAt = reader.GetDateTime(
                reader.GetOrdinal("CreatedAt")),

            UpdatedAt = reader["UpdatedAt"] == DBNull.Value
                ? null
                : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
        };

        // Result set 2: order items.
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                order.Items.Add(new OrderItemModel
                {
                    OrderItemId = reader.GetInt32(
                        reader.GetOrdinal("OrderItemId")),
                    ProductId = reader.GetInt32(
                        reader.GetOrdinal("ProductId")),
                    ProductName = reader.GetString(
                        reader.GetOrdinal("ProductName")),
                    UnitName = reader.GetString(
                        reader.GetOrdinal("UnitName")),
                    RequestedQuantity = reader.GetDecimal(
                        reader.GetOrdinal("RequestedQuantity")),
                    ConfirmedQuantity = reader["ConfirmedQuantity"] == DBNull.Value
                        ? null
                        : reader.GetDecimal(
                            reader.GetOrdinal("ConfirmedQuantity")),
                    ItemStatus = reader.GetByte(
                        reader.GetOrdinal("ItemStatus"))
                });
            }
        }

        return order;
    }

    public async Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(
        int orderId,
        int userId)
    {
        var history = new List<OrderStatusHistoryModel>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = new SqlCommand(
            "dbo.USP_Order_GetStatusHistory", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            history.Add(new OrderStatusHistoryModel
            {
                OldStatus = reader["OldStatus"] == DBNull.Value
                    ? null
                    : reader.GetByte(reader.GetOrdinal("OldStatus")),

                NewStatus = reader.GetByte(
                    reader.GetOrdinal("NewStatus")),

                ChangedAt = reader.GetDateTime(
                    reader.GetOrdinal("ChangedAt"))
            });
        }

        return history;
    }
}