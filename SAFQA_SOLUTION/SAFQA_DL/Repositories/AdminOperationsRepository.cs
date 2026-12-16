using System.Data;
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;

namespace SAFQA_DL.Repositories;

public class AdminOperationsRepository : IAdminOperationsRepository
{
    private readonly IDbConnectionFactory _connectionFactory;

    public AdminOperationsRepository(IDbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    private SqlCommand CreateCommand(
        SqlConnection connection,
        string procedureName)
    {
        return new SqlCommand(procedureName, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static void AddPeriod(
        SqlCommand command,
        int actorUserId,
        DateTime? fromDate,
        DateTime? toDate)
    {
        command.Parameters.Add("@ActorUserId", SqlDbType.Int).Value = actorUserId;
        command.Parameters.Add("@FromDate", SqlDbType.Date).Value =
            (object?)fromDate?.Date ?? DBNull.Value;
        command.Parameters.Add("@ToDate", SqlDbType.Date).Value =(object?)toDate?.Date ?? DBNull.Value;
    }

    private async Task<T> ReadSingleAsync<T>(
        string procedureName,
        Action<SqlCommand> addParameters,
        Func<SqlDataReader, T> map)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = CreateCommand(connection, procedureName);
        addParameters(command);

        await using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException(
                $"{procedureName} returned no result.");

        return map(reader);
    }

    private async Task<List<T>> ReadListAsync<T>(
        string procedureName,
        Action<SqlCommand> addParameters,
        Func<SqlDataReader, T> map)
    {
        var items = new List<T>();

        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = CreateCommand(connection, procedureName);
        addParameters(command);

        await using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
            items.Add(map(reader));

        return items;
    }

    private async Task ExecuteAsync(
        string procedureName,
        Action<SqlCommand> addParameters)
    {
        await using var connection = _connectionFactory.CreateConnection();
        await connection.OpenAsync();

        await using var command = CreateCommand(connection, procedureName);
        addParameters(command);

        await command.ExecuteNonQueryAsync();
    }

    private static string? NullableString(SqlDataReader r, string name)
    {
        return r[name] == DBNull.Value ? null : r.GetString(r.GetOrdinal(name));
    }

    private static DateTime? NullableDate(SqlDataReader r, string name)
    {
        return r[name] == DBNull.Value ? null : r.GetDateTime(r.GetOrdinal(name));
    }

    private static DeliveryModel MapDelivery(SqlDataReader r)
    {
        return new DeliveryModel
        {
            DeliveryId = r.GetInt32(r.GetOrdinal("DeliveryId")),
            OrderId = r.GetInt32(r.GetOrdinal("OrderId")),
            OrderNumber = r.GetString(r.GetOrdinal("OrderNumber")),
            CustomerName = r.GetString(r.GetOrdinal("CustomerName")),
            CustomerPhone = NullableString(r, "CustomerPhone"),
            DeliveryCity = r.GetString(r.GetOrdinal("DeliveryCity")),
            DeliveryArea = r.GetString(r.GetOrdinal("DeliveryArea")),
            DeliveryAddress = r.GetString(r.GetOrdinal("DeliveryAddress")),
            //DeliveryNotes = NullableString(r, "DeliveryNotes"),
            CourierName = NullableString(r, "CourierName"),
            CourierPhone = NullableString(r, "CourierPhone"),
            DeliveryFee = r.GetDecimal(r.GetOrdinal("DeliveryFee")),
            DeliveryStatus = r.GetByte(r.GetOrdinal("DeliveryStatus")),
            DeliveryStatusName = NullableString(r, "DeliveryStatusName"),
            DeliveredAt = NullableDate(r, "DeliveredAt"),
            Notes = NullableString(r, "Notes"),
            CreatedAt = r.GetDateTime(r.GetOrdinal("CreatedAt")),
            TotalCount = r.GetOrdinal("TotalCount") >= 0
                ? Convert.ToInt32(r["TotalCount"])
                : 0
        };
    }

    public Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId,
        byte? deliveryStatus,
        DateTime? fromDate,
        DateTime? toDate,
        string? search,
        int page,
        int pageSize)
    {
        return ReadListAsync(
            "dbo.USP_Admin_Delivery_GetPaged",
            cmd =>
            {
                cmd.Parameters.Add("@ActorUserId", SqlDbType.Int).Value = actorUserId;
                cmd.Parameters.Add("@DeliveryStatus", SqlDbType.TinyInt).Value =
                    (object?)deliveryStatus ?? DBNull.Value;
                cmd.Parameters.Add("@FromDate", SqlDbType.Date).Value =
                    (object?)fromDate?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@ToDate", SqlDbType.Date).Value =
                    (object?)toDate?.Date ?? DBNull.Value;
                cmd.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value =
                    (object?)search ?? DBNull.Value;
                cmd.Parameters.Add("@Page", SqlDbType.Int).Value = page;
                cmd.Parameters.Add("@PageSize", SqlDbType.Int).Value = pageSize;
            },
            MapDelivery);
    }

    public async Task<DeliveryModel?> GetDeliveryByOrderAsync(
        int orderId,
        int actorUserId)
    {
        var items = await ReadListAsync(
            "dbo.USP_Admin_Delivery_GetByOrder",
            cmd =>
            {
                cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                cmd.Parameters.Add("@ActorUserId", SqlDbType.Int).Value = actorUserId;
            },
            MapDelivery);

        return items.FirstOrDefault();
    }

    public Task AssignDeliveryAsync(
        int orderId,
        string courierName,
        string courierPhone,
        int actorUserId,
        string ipAddress)
    {
        return ExecuteAsync(
            "dbo.USP_Admin_Delivery_Assign",
            cmd =>
            {
                cmd.Parameters.Add("@OrderId", SqlDbType.Int).Value = orderId;
                cmd.Parameters.Add("@CourierName", SqlDbType.NVarChar, 150).Value = courierName;
                cmd.Parameters.Add("@CourierPhone", SqlDbType.NVarChar, 20).Value = courierPhone;
                cmd.Parameters.Add("@ActorUserId", SqlDbType.Int).Value = actorUserId;
                cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 45).Value = ipAddress;
            });
    }

    public Task SetDeliveryStatusAsync(
        int deliveryId,
        byte newStatus,
        string? notes,
        int actorUserId,
        string ipAddress)
    {
        return ExecuteAsync(
            "dbo.USP_Admin_Delivery_SetStatus",
            cmd =>
            {
                cmd.Parameters.Add("@DeliveryId", SqlDbType.Int).Value = deliveryId;
                cmd.Parameters.Add("@NewStatus", SqlDbType.TinyInt).Value = newStatus;
                cmd.Parameters.Add("@Notes", SqlDbType.NVarChar, 500).Value =
                    (object?)notes ?? DBNull.Value;
                cmd.Parameters.Add("@ActorUserId", SqlDbType.Int).Value = actorUserId;
                cmd.Parameters.Add("@IPAddress", SqlDbType.NVarChar, 45).Value = ipAddress;
            });
    }

    public Task<OrdersTotalReportModel> GetOrdersTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadSingleAsync(
            "dbo.USP_Admin_Report_OrdersTotal",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new OrdersTotalReportModel
            {
                TotalOrders = r.GetInt32(r.GetOrdinal("TotalOrders"))
            });
    }

    public Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadListAsync(
            "dbo.USP_Admin_Report_OrdersByStatus",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new OrdersByStatusReportModel
            {
                OrderStatus = r.GetByte(r.GetOrdinal("OrderStatus")),
                StatusName = r.GetString(r.GetOrdinal("StatusName")),
                TotalOrders = r.GetInt32(r.GetOrdinal("TotalOrders"))
            });
    }

    public Task<OrdersValueReportModel> GetOrdersValueAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadSingleAsync(
            "dbo.USP_Admin_Report_OrdersValue",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new OrdersValueReportModel
            {
                VerifiedPayments = r.GetDecimal(r.GetOrdinal("VerifiedPayments")),
                CompletedRefunds = r.GetDecimal(r.GetOrdinal("CompletedRefunds")),
                NetOrderValue = r.GetDecimal(r.GetOrdinal("NetOrderValue"))
            });
    }

    public Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadSingleAsync(
            "dbo.USP_Admin_Report_PurchasesTotal",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new PurchasesTotalReportModel
            {
                TotalPurchaseCost = r.GetDecimal(r.GetOrdinal("TotalPurchaseCost"))
            });
    }

    public Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadSingleAsync(
            "dbo.USP_Admin_Report_InitialProductMargin",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new InitialProductMarginReportModel
            {
                GoodsSellingValue = r.GetDecimal(r.GetOrdinal("GoodsSellingValue")),
                ActualPurchaseCost = r.GetDecimal(r.GetOrdinal("ActualPurchaseCost")),
                InitialProductMargin = r.GetDecimal(r.GetOrdinal("InitialProductMargin"))
            });
    }

    public Task<List<TopProductReportModel>> GetTopProductsAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadListAsync(
            "dbo.USP_Admin_Report_TopProducts",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new TopProductReportModel
            {
                ProductId = r.GetInt32(r.GetOrdinal("ProductId")),
                ProductName = r.GetString(r.GetOrdinal("ProductName")),
                OrderCount = r.GetInt32(r.GetOrdinal("OrderCount"))
            });
    }

    public Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadListAsync(
            "dbo.USP_Admin_Report_PurchasesBySupplier",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new PurchasesBySupplierReportModel
            {
                SupplierId = r.GetInt32(r.GetOrdinal("SupplierId")),
                SupplierName = r.GetString(r.GetOrdinal("SupplierName")),
                PurchaseCount = r.GetInt32(r.GetOrdinal("PurchaseCount")),
                TotalQuantity = r.GetDecimal(r.GetOrdinal("TotalQuantity")),
                TotalPurchaseCost = r.GetDecimal(r.GetOrdinal("TotalPurchaseCost"))
            });
    }

    public Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        return ReadSingleAsync(
            "dbo.USP_Admin_Report_RevenueBreakdown",
            cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
            r => new RevenueBreakdownReportModel
            {
                GoodsValue = r.GetDecimal(r.GetOrdinal("GoodsValue")),
                GoodsPurchaseCost = r.GetDecimal(r.GetOrdinal("GoodsPurchaseCost")),
                InitialProductMargin = r.GetDecimal(r.GetOrdinal("InitialProductMargin")),
                DeliveryFees = r.GetDecimal(r.GetOrdinal("DeliveryFees"))
            });
    }
}