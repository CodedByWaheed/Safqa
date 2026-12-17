using Microsoft.Data.SqlClient;
using SAFQA_DL.Data;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Reports;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Repositories
{
    public class ReportsRepository : IReportsRepository
    {   
        private readonly IDbConnectionFactory _connectionFactory;

        public ReportsRepository(IDbConnectionFactory connectionFactory)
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
            command.Parameters.Add("@ToDate", SqlDbType.Date).Value = (object?)toDate?.Date ?? DBNull.Value;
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





        public Task<OrdersTotalReportModel> GetOrdersTotalAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            return ReadSingleAsync(
                "dbo.USP_Admin_Report_OrdersTotal",
                cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
                r => new OrdersTotalReportModel
                {
                    TotalOrders = r.GetInt32(r.GetOrdinal("TotalOrders"))
                });
        }

        public Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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

        public Task<OrdersValueReportModel> GetOrdersValueAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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

        public Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
        {
            return ReadSingleAsync(
                "dbo.USP_Admin_Report_PurchasesTotal",
                cmd => AddPeriod(cmd, actorUserId, fromDate, toDate),
                r => new PurchasesTotalReportModel
                {
                    TotalPurchaseCost = r.GetDecimal(r.GetOrdinal("TotalPurchaseCost"))
                });
        }

        public Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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

        public Task<List<TopProductReportModel>> GetTopProductsAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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

        public Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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

        public Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(int actorUserId, DateTime? fromDate, DateTime? toDate)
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
}
