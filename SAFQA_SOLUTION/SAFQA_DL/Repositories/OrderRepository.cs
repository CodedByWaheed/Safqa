using System.Data.Common;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Orders.Admin;
using System.Data;

namespace SAFQA_DL.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public OrderRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    private async Task<DbConnection> OpenConnectionAsync()
    {
        var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        return connection;
    }

    private static DbCommand CreateCommand(DbConnection connection,string procedureName)
    {
        var command = connection.CreateCommand();
        command.CommandText = procedureName;
        command.CommandType = CommandType.StoredProcedure;
        return command;
    }

    private static void AddParameter(DbCommand command,string name,DbType type,object? value,int? size = null)
    {
        var parameter = command.CreateParameter();
        parameter.ParameterName = name;
        parameter.DbType = type;
        parameter.Value = value ?? DBNull.Value;

        if (size.HasValue)
            parameter.Size = size.Value;

        command.Parameters.Add(parameter);
    }

    private static string? ReadNullableString(DbDataReader reader, string column)
    {
        int index = reader.GetOrdinal(column);
        return reader.IsDBNull(index) ? null : reader.GetString(index);
    }

    public async Task<CreateOrderResultModel> CreateOrderAsync(int userId,string? customerNotes)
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

    public async Task<(List<OrderListItemModel> Items, int TotalOrders)> GetOrdersAsync(int userId, byte? status, int page, int pageSize)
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

    public async Task<OrderModel?> GetOrderByIdAsync(int orderId,int userId)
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

    public async Task<int?> GetUserIdByOrderIdAsync(int OrderId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();
        await using var command = new SqlCommand("select UserId from Orders where OrderId = @OrderId", connection);
       
        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = OrderId;
        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
            return null;
        return reader.GetInt32(reader.GetOrdinal("UserId"));
    }
    public async Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(int orderId,int userId)
    {
        var history = new List<OrderStatusHistoryModel>();

        await using var connection = _connectionFactory.CreateConnection();
        

        await using var command = new SqlCommand("dbo.USP_Order_GetStatusHistory", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
        command.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;

        await connection.OpenAsync();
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

    public async Task<List<AdminOrderListItem>> GetAdminOrdersAsync(string? search, byte? status, int page, int pageSize)
    {
        var result = new List<AdminOrderListItem>();

        await using var connection = _connectionFactory.CreateConnection();

        await using var command = new SqlCommand("dbo.USP_Admin_Order_GetPaged", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add("@Search", SqlDbType.NVarChar).Value = search ;
        command.Parameters.Add("@OrderStatus", SqlDbType.Char).Value = status ;
        command.Parameters.Add("@PageNumber", SqlDbType.Int).Value = page;
        command.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new AdminOrderListItem
            {
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                CustomerEmail = reader.GetString(reader.GetOrdinal("CustomerEmail")),
                CustomerPhone = ReadNullableString(reader, "CustomerPhone"),
                OrderStatus = reader.GetByte(reader.GetOrdinal("OrderStatus")),
                RoundId = reader.IsDBNull(reader.GetOrdinal("RoundId"))? null : reader.GetInt32(reader.GetOrdinal("RoundId")),
                RoundStatus = reader.IsDBNull(reader.GetOrdinal("RoundStatus"))? null: reader.GetByte(reader.GetOrdinal("RoundStatus")),
                QuoteId = reader.IsDBNull(reader.GetOrdinal("QuoteId"))? null : reader.GetInt64(reader.GetOrdinal("QuoteId")),
                QuoteStatus = reader.IsDBNull(reader.GetOrdinal("QuoteStatus"))? null: reader.GetByte(reader.GetOrdinal("QuoteStatus")),
                RequiredAdvanceAmount = reader.GetDecimal(reader.GetOrdinal("RequiredAdvanceAmount")),
                DeliveryFee = reader.GetDecimal(reader.GetOrdinal("DeliveryFee")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))? null: reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
            });
        }

        return result;
    }

    public async Task<OrderDetails?> GetAdminOrderDetailsAsync(int orderId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = CreateCommand(connection, "dbo.USP_Admin_Order_GetDetails");

        AddParameter(command, "@OrderId", DbType.Int32, orderId);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var order = new OrderDetails
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
            CustomerEmail = reader.GetString(reader.GetOrdinal("CustomerEmail")),
            CustomerPhone = ReadNullableString(reader, "CustomerPhone"),
            OrderStatus = reader.GetByte(reader.GetOrdinal("OrderStatus")),
            CustomerNotes = ReadNullableString(reader, "CustomerNotes"),
            DeliveryCity = reader.GetString(reader.GetOrdinal("DeliveryCity")),
            DeliveryArea = reader.GetString(reader.GetOrdinal("DeliveryArea")),
            DeliveryAddress = reader.GetString(reader.GetOrdinal("DeliveryAddress")),
            DeliveryNotes = ReadNullableString(reader, "DeliveryNotes"),
            RoundId = reader.IsDBNull(reader.GetOrdinal("RoundId"))? null: reader.GetInt32(reader.GetOrdinal("RoundId")),
            RoundStatus = reader.IsDBNull(reader.GetOrdinal("RoundStatus"))? null: reader.GetByte(reader.GetOrdinal("RoundStatus")),
            QuoteId = reader.IsDBNull(reader.GetOrdinal("QuoteId"))? null: reader.GetInt64(reader.GetOrdinal("QuoteId")),
            QuoteStatus = reader.IsDBNull(reader.GetOrdinal("QuoteStatus"))? null: reader.GetByte(reader.GetOrdinal("QuoteStatus")),
            RequiredAdvanceAmount = reader.GetDecimal(reader.GetOrdinal("RequiredAdvanceAmount")),
            DeliveryFee = reader.GetDecimal(reader.GetOrdinal("DeliveryFee")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))? null: reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
        };

        // Result set 2: Items
        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            order.Items.Add(new OrderItemDetails
            {
                OrderItemId = reader.GetInt32(reader.GetOrdinal("OrderItemId")),
                ProductId = reader.GetInt32(reader.GetOrdinal("ProductId")),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                RequestedQuantity = reader.GetDecimal(
                    reader.GetOrdinal("RequestedQuantity")),
                ConfirmedQuantity = reader.IsDBNull(
                    reader.GetOrdinal("ConfirmedQuantity"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("ConfirmedQuantity")),
                UnitSellingPrice = reader.IsDBNull(
                    reader.GetOrdinal("UnitSellingPrice"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("UnitSellingPrice")),
                ItemStatus = reader.GetByte(reader.GetOrdinal("ItemStatus")),
                Notes = ReadNullableString(reader, "Notes")
            });
        }

        // Result set 3: Invoice
        await reader.NextResultAsync();

        if (await reader.ReadAsync())
        {
            order.Invoice = new InvoiceHeader
            {
                InvoiceId = reader.GetInt32(reader.GetOrdinal("InvoiceId")),
                InvoiceNumber = reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                IssueDate = reader.GetDateTime(reader.GetOrdinal("IssueDate")),
                Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                DeliveryFee = reader.GetDecimal(reader.GetOrdinal("DeliveryFee")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                InvoiceStatus = reader.GetByte(reader.GetOrdinal("InvoiceStatus")),
                Notes = ReadNullableString(reader, "Notes"),
                SellerName = reader.GetString(reader.GetOrdinal("SellerName")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                CustomerPhone = ReadNullableString(reader, "CustomerPhone"),
                CustomerEmail = ReadNullableString(reader, "CustomerEmail")
            };
        }

        return order;
    }

    private async Task ExecuteAsync(string procedure,Action<DbCommand> configure)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = CreateCommand(connection, procedure);

        configure(command);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }

    public Task SetAvailabilityAsync(int orderId, string itemsJson)
    {
        return ExecuteAsync("dbo.USP_Admin_Order_SetAvailability",
            command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@ItemsJson", DbType.String, itemsJson);
            });
    }

    public Task SetItemDecisionAsync(int orderId, string itemsJson, int adminUserId)
    {
        return ExecuteAsync("dbo.USP_Admin_Order_SetItemDecision",command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@ItemsJson", DbType.String, itemsJson);
                AddParameter(command, "@AdminUserId", DbType.Int32, adminUserId);
            });
    }

    public Task SetPricingAsync(int orderId,string itemsJson,decimal deliveryFee,decimal requiredAdvanceAmount)
    {
        return ExecuteAsync("dbo.USP_Admin_Order_SetPricing",command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@ItemsJson", DbType.String, itemsJson);
                AddParameter(command, "@DeliveryFee", DbType.Decimal, deliveryFee);
                AddParameter(command, "@RequiredAdvanceAmount", DbType.Decimal, requiredAdvanceAmount);
            });
    }

    public Task RecordCustomerApprovalAsync(int orderId,bool approved,int adminUserId,string sellerName,string? notes)
    {
        return ExecuteAsync("dbo.USP_Admin_Order_RecordCustomerApproval",command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@Approved", DbType.Boolean, approved);
                AddParameter(command, "@AdminUserId", DbType.Int32, adminUserId);
                AddParameter(command, "@SellerName", DbType.String, sellerName, 150);
                AddParameter(command, "@Notes", DbType.String, notes, 500);
            });
    }

    public Task CreateOrderNoteAsync(int orderId, int userId, string note){
        return ExecuteAsync("dbo.USP_Admin_OrderNote_Create",command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@UserId", DbType.Int32, userId);
                AddParameter(command, "@Note", DbType.String, note, 1000);
            });
    }

    public async Task<List<OrderNoteDetails>> GetOrderNotesAsync(int orderId, int page, int pageSize)
    {
        var result = new List<OrderNoteDetails>();

        await using var connection = await OpenConnectionAsync();
        await using var command =
        CreateCommand(connection, "dbo.USP_Admin_OrderNote_GetPaged");

        AddParameter(command, "@OrderId", DbType.Int32, orderId);
        AddParameter(command, "@PageNumber", DbType.Int32, page);
        AddParameter(command, "@PageSize", DbType.Int32, pageSize);
        //await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new OrderNoteDetails
            {
                OrderNoteId = reader.GetInt32(reader.GetOrdinal("OrderNoteId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
                AdminName = reader.GetString(reader.GetOrdinal("AdminName")),
                Note = reader.GetString(reader.GetOrdinal("Note")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
            });
        }

        return result;
    }

    public Task DecideCancellationAsync(int orderId,bool approved,int adminUserId,string reason,byte purchasedStatus,byte plannedStatus,byte cancelledStatus)
    {
        return ExecuteAsync("dbo.USP_Admin_Order_CancellationDecision",command =>
            {
                AddParameter(command, "@OrderId", DbType.Int32, orderId);
                AddParameter(command, "@Approved", DbType.Boolean, approved);
                AddParameter(command, "@AdminUserId", DbType.Int32, adminUserId);
                AddParameter(command, "@Reason", DbType.String, reason, 500);
                AddParameter(command, "@PurchasedStatus", DbType.Byte, purchasedStatus);
                AddParameter(command, "@PlannedStatus", DbType.Byte, plannedStatus);
                AddParameter(command, "@CancelledStatus", DbType.Byte, cancelledStatus);
            });
    }

    public async Task<List<OrderStatusHistoryItem>> GetStatusHistoryAsync(int orderId)
    {
        var result = new List<OrderStatusHistoryItem>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command =
            CreateCommand(connection, "dbo.USP_Admin_Order_GetStatusHistory");

        AddParameter(command, "@OrderId", DbType.Int32, orderId);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new OrderStatusHistoryItem
            {
                HistoryId = reader.GetInt32(reader.GetOrdinal("HistoryId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                OldStatus = reader.IsDBNull(reader.GetOrdinal("OldStatus"))
                    ? null
                    : reader.GetByte(reader.GetOrdinal("OldStatus")),
                NewStatus = reader.GetByte(reader.GetOrdinal("NewStatus")),
                ChangedByUserId = reader.GetInt32(
                    reader.GetOrdinal("ChangedByUserId")),
                ChangedByName = reader.GetString(
                    reader.GetOrdinal("ChangedByName")),
                ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt")),
                Notes = ReadNullableString(reader, "Notes")
            });
        }

        return result;
    }

    public async Task<List<CustomerOrderListItem>> GetCustomerOrdersAsync(int userId, int page, int pageSize)
    {
        var result = new List<CustomerOrderListItem>();

        await using var connection = _connectionFactory.CreateConnection();
        await using var command =
            CreateCommand(connection, "dbo.USP_Customer_Order_GetPaged");

        AddParameter(command, "@UserId", DbType.Int32, userId);
        AddParameter(command, "@PageNumber", DbType.Int32, page);
        AddParameter(command, "@PageSize", DbType.Int32, pageSize);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new CustomerOrderListItem
            {
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
                OrderStatus = reader.GetByte(reader.GetOrdinal("OrderStatus")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))
                    ? null
                    : reader.GetDateTime(reader.GetOrdinal("UpdatedAt")),
                DeliveryCity = reader.GetString(reader.GetOrdinal("DeliveryCity")),
                DeliveryArea = reader.GetString(reader.GetOrdinal("DeliveryArea")),
                RequiredAdvanceAmount = reader.GetDecimal(
                    reader.GetOrdinal("RequiredAdvanceAmount")),
                InvoiceNumber = ReadNullableString(reader, "InvoiceNumber"),
                TotalAmount = reader.IsDBNull(reader.GetOrdinal("TotalAmount"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                TotalCount = reader.GetInt32(reader.GetOrdinal("TotalCount"))
            });
        }

        return result;
    }

    public async Task<CustomerOrderDetails?> GetCustomerOrderDetailsAsync(int orderId, int userId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command =
            CreateCommand(connection, "dbo.USP_Customer_Order_GetDetails");

        AddParameter(command, "@OrderId", DbType.Int32, orderId);
        AddParameter(command, "@UserId", DbType.Int32, userId);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var order = new CustomerOrderDetails
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            OrderNumber = reader.GetString(reader.GetOrdinal("OrderNumber")),
            OrderStatus = reader.GetByte(reader.GetOrdinal("OrderStatus")),
            CustomerNotes = ReadNullableString(reader, "CustomerNotes"),
            DeliveryCity = reader.GetString(reader.GetOrdinal("DeliveryCity")),
            DeliveryArea = reader.GetString(reader.GetOrdinal("DeliveryArea")),
            DeliveryAddress = reader.GetString(reader.GetOrdinal("DeliveryAddress")),
            DeliveryNotes = ReadNullableString(reader, "DeliveryNotes"),
            RequiredAdvanceAmount = reader.GetDecimal(
                reader.GetOrdinal("RequiredAdvanceAmount")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
            UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt"))
                ? null
                : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
        };

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            order.Items.Add(new CustomerOrderItem
            {
                OrderItemId = reader.GetInt32(reader.GetOrdinal("OrderItemId")),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                RequestedQuantity = reader.GetDecimal(
                    reader.GetOrdinal("RequestedQuantity")),
                ConfirmedQuantity = reader.IsDBNull(
                    reader.GetOrdinal("ConfirmedQuantity"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("ConfirmedQuantity")),
                UnitSellingPrice = reader.IsDBNull(
                    reader.GetOrdinal("UnitSellingPrice"))
                    ? null
                    : reader.GetDecimal(reader.GetOrdinal("UnitSellingPrice")),
                ItemStatus = reader.GetByte(reader.GetOrdinal("ItemStatus"))
            });
        }

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            order.StatusHistory.Add(new CustomerStatusHistoryItem
            {
                OldStatus = reader.IsDBNull(reader.GetOrdinal("OldStatus"))
                    ? null
                    : reader.GetByte(reader.GetOrdinal("OldStatus")),
                NewStatus = reader.GetByte(reader.GetOrdinal("NewStatus")),
                ChangedAt = reader.GetDateTime(reader.GetOrdinal("ChangedAt"))
            });
        }

        return order;
    }

    private async Task<InvoiceDetails?> GetInvoiceAsync(string procedure, int orderId, int? userId)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await using var command = CreateCommand(connection, procedure);

        AddParameter(command, "@OrderId", DbType.Int32, orderId);

        if (userId.HasValue)
            AddParameter(command, "@UserId", DbType.Int32, userId.Value);
        await connection.OpenAsync();
        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var invoice = new InvoiceDetails
        {
            Header = new InvoiceHeader
            {
                InvoiceId = reader.GetInt32(reader.GetOrdinal("InvoiceId")),
                InvoiceNumber = reader.GetString(reader.GetOrdinal("InvoiceNumber")),
                IssueDate = reader.GetDateTime(reader.GetOrdinal("IssueDate")),
                Subtotal = reader.GetDecimal(reader.GetOrdinal("Subtotal")),
                DeliveryFee = reader.GetDecimal(reader.GetOrdinal("DeliveryFee")),
                TotalAmount = reader.GetDecimal(reader.GetOrdinal("TotalAmount")),
                InvoiceStatus = reader.GetByte(reader.GetOrdinal("InvoiceStatus")),
                Notes = ReadNullableString(reader, "Notes"),
                SellerName = reader.GetString(reader.GetOrdinal("SellerName")),
                CustomerName = reader.GetString(reader.GetOrdinal("CustomerName")),
                CustomerPhone = ReadNullableString(reader, "CustomerPhone"),
                CustomerEmail = ReadNullableString(reader, "CustomerEmail")
            }
        };

        await reader.NextResultAsync();

        while (await reader.ReadAsync())
        {
            invoice.Items.Add(new InvoiceItemDetails
            {
                InvoiceItemId = reader.GetInt32(reader.GetOrdinal("InvoiceItemId")),
                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
                UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
                Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),
                UnitPrice = reader.GetDecimal(reader.GetOrdinal("UnitPrice")),
                LineTotal = reader.GetDecimal(reader.GetOrdinal("LineTotal"))
            });
        }

        return invoice;
    }

    public Task<InvoiceDetails?> GetAdminInvoiceAsync(int orderId)
        => GetInvoiceAsync("dbo.USP_Admin_Order_GetInvoice", orderId, null);

    public Task<InvoiceDetails?> GetCustomerInvoiceAsync(int orderId, int userId)
        => GetInvoiceAsync("dbo.USP_Customer_Order_GetInvoice", orderId, userId);
}
