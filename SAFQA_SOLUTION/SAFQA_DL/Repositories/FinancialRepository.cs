
using Microsoft.Data.SqlClient;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Finance;
using System.Data;
using System.Text.Json;

namespace SAFQA_DL.Repositories;

public class FinancialRepository : IFinancialRepository
{
    private readonly IDbConnectionFactory _factory;

    public FinancialRepository(IDbConnectionFactory factory)
    {
        _factory = factory;
    }

    private async Task<SqlConnection> OpenAsync()
    {
        var connection = _factory.CreateConnection();
        await connection.OpenAsync();
        return connection;
    }

    private static SqlCommand CreateCommand(SqlConnection connection, string procedure)
    {
        return new SqlCommand(procedure, connection)
        {
            CommandType = CommandType.StoredProcedure
        };
    }

    private static void Add(SqlCommand cmd, string name, SqlDbType type,object? value, int size = 0)
    {
        SqlParameter p;

        if (size != 0)
            p = cmd.Parameters.Add(name, type, size);
        else
            p = cmd.Parameters.Add(name, type);

        p.Value = value ?? DBNull.Value;
    }
    private static int AddOutput(SqlCommand cmd, string name)
    {
        var p = cmd.Parameters.Add(name, SqlDbType.Int);
        p.Direction = ParameterDirection.Output;
        return 0;
    }

    public async Task<int> RecordPaymentAsync(int orderId, int adminUserId,byte paymentType, byte paymentMethod, decimal amount, string? transactionReference, string? notes, DateTime? paidAt)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Payment_Record");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@Amount", SqlDbType.Decimal, amount);
        Add(cmd, "@PaymentType", SqlDbType.TinyInt, paymentType);
        Add(cmd, "@PaymentMethod", SqlDbType.TinyInt, paymentMethod);
        Add(cmd, "@TransactionReference", SqlDbType.NVarChar, transactionReference, 100);
        Add(cmd, "@Notes", SqlDbType.NVarChar, notes, 500);
        Add(cmd, "@PaidAt", SqlDbType.DateTime2, paidAt);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        var output = cmd.Parameters.Add("@PaymentId", SqlDbType.Int);
        output.Direction = ParameterDirection.Output;

        await cmd.ExecuteNonQueryAsync();
        return (int)output.Value;
    }

    public async Task DecidePaymentAsync(int orderId, int paymentId, int adminUserId,bool approved, string? rejectionReason)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Payment_Decide");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@PaymentId", SqlDbType.Int, paymentId);
        Add(cmd, "@Approved", SqlDbType.Bit, approved);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);
        Add(cmd, "@RejectionReason", SqlDbType.NVarChar, rejectionReason, 500);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<PaymentRecord>> GetPaymentsAsync( int orderId, int userId, bool isAdmin)
    {
        var result = new List<PaymentRecord>();

        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Payment_GetByOrder");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@UserId", SqlDbType.Int, userId);
        Add(cmd, "@IsAdmin", SqlDbType.Bit, isAdmin);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new PaymentRecord
            {
                PaymentId = reader.GetInt32(reader.GetOrdinal("PaymentId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                PaymentType = reader.GetByte(reader.GetOrdinal("PaymentType")),
                PaymentMethod = reader.GetByte(reader.GetOrdinal("PaymentMethod")),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                PaymentStatus = reader.GetByte(reader.GetOrdinal("PaymentStatus")),
                TransactionReference = GetString(reader, "TransactionReference"),
                Notes = GetString(reader, "Notes"),
                RejectionReason = GetString(reader, "RejectionReason"),
                PaidAt = GetDate(reader, "PaidAt"),
                VerifiedAt = GetDate(reader, "VerifiedAt"),
                VerifiedByUserId = GetInt(reader, "VerifiedByUserId"),
                RecordedByUserId = GetInt(reader, "RecordedByUserId"),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
            });
        }

        return result;
    }

    public async Task<PaymentSummary?> GetPaymentSummaryAsync(int orderId, int userId, bool isAdmin)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Payment_GetSummary");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@UserId", SqlDbType.Int, userId);
        Add(cmd, "@IsAdmin", SqlDbType.Bit, isAdmin);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new PaymentSummary
        {
            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
            RequiredAdvanceAmount = reader.GetDecimal(reader.GetOrdinal("RequiredAdvanceAmount")),
            InvoiceTotal = reader.GetDecimal(reader.GetOrdinal("InvoiceTotal")),
            VerifiedPayments = reader.GetDecimal(reader.GetOrdinal("VerifiedPayments")),
            QualifyingAdvancePayments = reader.GetDecimal(reader.GetOrdinal("QualifyingAdvancePayments")),
            CompletedRefunds = reader.GetDecimal(reader.GetOrdinal("CompletedRefunds")),
            NetPaid = reader.GetDecimal(reader.GetOrdinal("NetPaid")),
            RemainingBalance = reader.GetDecimal(reader.GetOrdinal("RemainingBalance")),
            OverpaymentAmount = reader.GetDecimal(reader.GetOrdinal("OverpaymentAmount"))
        };
    }

    public async Task<int> CreatePurchaseAsync(int orderId, int adminUserId, int supplierId,string itemsJson, string? notes)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Purchase_Create");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@SupplierId", SqlDbType.Int, supplierId);
        Add(cmd, "@ItemsJson", SqlDbType.NVarChar, itemsJson, -1);
        Add(cmd, "@Notes", SqlDbType.NVarChar, notes, 1000);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        var output = cmd.Parameters.Add("@PurchaseId", SqlDbType.Int);
        output.Direction = ParameterDirection.Output;

        await cmd.ExecuteNonQueryAsync();
        return (int)output.Value;
    }

    public async Task UpdatePlannedPurchaseAsync(int purchaseId, int adminUserId, int supplierId, string itemsJson, string? notes)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Purchase_UpdatePlanned");

        Add(cmd, "@PurchaseId", SqlDbType.Int, purchaseId);
        Add(cmd, "@SupplierId", SqlDbType.Int, supplierId);
        Add(cmd, "@ItemsJson", SqlDbType.NVarChar, itemsJson, -1);
        Add(cmd, "@Notes", SqlDbType.NVarChar, notes, 1000);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task CompletePurchaseAsync(int purchaseId, int adminUserId)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Purchase_Complete");

        Add(cmd, "@PurchaseId", SqlDbType.Int, purchaseId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        await cmd.ExecuteNonQueryAsync();
    }

    //public async Task<List<PurchaseRecord>> GetPurchasesAsync(int orderId, int adminUserId)
    //{
    //    var result = new List<PurchaseRecord>();

    //    await using var con = await OpenAsync();
    //    await using var cmd = CreateCommand(con, "dbo.USP_Purchase_GetByOrder");

    //    Add(cmd, "@OrderId", SqlDbType.Int, orderId);
    //    Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

    //    await using var reader = await cmd.ExecuteReaderAsync();

    //    var byId = new Dictionary<int, PurchaseRecord>();

    //    while (await reader.ReadAsync())
    //    {
    //        var item = new PurchaseRecord
    //        {
    //            PurchaseId = reader.GetInt32(reader.GetOrdinal("PurchaseId")),
    //            OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
    //            SupplierId = reader.GetInt32(reader.GetOrdinal("SupplierId")),
    //            SupplierName = reader.GetString(reader.GetOrdinal("SupplierName")),
    //            PurchaseDate = GetDate(reader, "PurchaseDate"),
    //            Status = reader.GetByte(reader.GetOrdinal("Status")),
    //            Notes = GetString(reader, "Notes"),
    //            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
    //        };

    //        byId[item.PurchaseId] = item;
    //        result.Add(item);
    //    }

    //    if (await reader.NextResultAsync())
    //    {
    //        while (await reader.ReadAsync())
    //        {
    //            int purchaseId = reader.GetInt32(reader.GetOrdinal("PurchaseId"));

    //            if (!byId.TryGetValue(purchaseId, out var purchase))
    //                continue;

    //            purchase.Items.Add(new PurchaseItemRecord
    //            {
    //                PurchaseItemId = reader.GetInt32(reader.GetOrdinal("PurchaseItemId")),
    //                OrderItemId = reader.GetInt32(reader.GetOrdinal("OrderItemId")),
    //                ProductName = reader.GetString(reader.GetOrdinal("ProductName")),
    //                UnitName = reader.GetString(reader.GetOrdinal("UnitName")),
    //                Quantity = reader.GetDecimal(reader.GetOrdinal("Quantity")),
    //                UnitCost = reader.GetDecimal(reader.GetOrdinal("UnitCost")),
    //                LineCost = reader.GetDecimal(reader.GetOrdinal("LineCost"))
    //            });
    //        }
    //    }

    //    return result;
    //}

    public async Task<int> CreateRefundAsync( int orderId, int paymentId, int adminUserId, decimal amount, string reason, string? notes)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Refund_Create");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@PaymentId", SqlDbType.Int, paymentId);
        Add(cmd, "@Amount", SqlDbType.Decimal, amount);
        Add(cmd, "@RefundReason", SqlDbType.NVarChar, reason, 500);
        Add(cmd, "@Notes", SqlDbType.NVarChar, notes, 500);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        var output = cmd.Parameters.Add("@RefundId", SqlDbType.Int);
        output.Direction = ParameterDirection.Output;

        await cmd.ExecuteNonQueryAsync();
        return (int)output.Value;
    }

    public async Task DecideRefundAsync(int orderId, int refundId, int adminUserId,bool approved, string? rejectionReason,string? transactionReference, string? notes)
    {
        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Refund_Decide");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@RefundId", SqlDbType.Int, refundId);
        Add(cmd, "@Approved", SqlDbType.Bit, approved);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);
        Add(cmd, "@RejectionReason", SqlDbType.NVarChar, rejectionReason, 500);
        Add(cmd, "@TransactionReference", SqlDbType.NVarChar, transactionReference, 100);
        Add(cmd, "@Notes", SqlDbType.NVarChar, notes, 500);

        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<RefundRecord>> GetRefundsAsync(int orderId, int adminUserId)
    {
        var result = new List<RefundRecord>();

        await using var con = await OpenAsync();
        await using var cmd = CreateCommand(con, "dbo.USP_Refund_GetByOrder");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            result.Add(new RefundRecord
            {
                RefundId = reader.GetInt32(reader.GetOrdinal("RefundId")),
                OrderId = reader.GetInt32(reader.GetOrdinal("OrderId")),
                PaymentId = GetInt(reader, "PaymentId"),
                PaymentMethod = GetByte(reader, "PaymentMethod"),
                Amount = reader.GetDecimal(reader.GetOrdinal("Amount")),
                RefundReason = reader.GetString(reader.GetOrdinal("RefundReason")),
                RefundStatus = reader.GetByte(reader.GetOrdinal("RefundStatus")),
                TransactionReference = GetString(reader, "TransactionReference"),
                RejectionReason = GetString(reader, "RejectionReason"),
                ProcessedByUserId = GetInt(reader, "ProcessedByUserId"),
                ProcessedByName = GetString(reader, "ProcessedByName"),
                Notes = GetString(reader, "Notes"),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                ProcessedAt = GetDate(reader, "ProcessedAt")
            });
        }

        return result;
    }

    private static string? GetString(SqlDataReader r, string name)
    {
        int i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetString(i);
    }

    private static DateTime? GetDate(SqlDataReader r, string name)
    {
        int i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetDateTime(i);
    }

    private static int? GetInt(SqlDataReader r, string name)
    {
        int i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetInt32(i);
    }

    private static byte? GetByte(SqlDataReader r, string name)
    {
        int i = r.GetOrdinal(name);
        return r.IsDBNull(i) ? null : r.GetByte(i);
    }
    public async Task<int> CreatePurchasePlanAsync(
    int orderId,
    int adminUserId)
    {
        await using var con = await OpenAsync();

        await using var cmd = CreateCommand(
            con,
            "dbo.USP_Purchase_CreateFromApprovedQuote");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        object? value = await cmd.ExecuteScalarAsync();

        return value is null || value == DBNull.Value
            ? 0
            : Convert.ToInt32(value);
    }
    public async Task<PurchaseDecisionResult>
    RecordPurchaseQualityDecisionAsync(
        int orderId,
        int purchaseId,
        int adminUserId,
        bool qualityAccepted,
        string? qualityNotes)
    {
        await using var con = await OpenAsync();

        await using var cmd = CreateCommand(
            con,
            "dbo.USP_Purchase_RecordQualityDecision");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@PurchaseId", SqlDbType.Int, purchaseId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);
        Add(cmd, "@QualityAccepted", SqlDbType.Bit, qualityAccepted);
        Add(cmd, "@QualityNotes", SqlDbType.NVarChar, qualityNotes, 500);

        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            throw new InvalidOperationException(
                "Purchase quality decision returned no result.");

        return new PurchaseDecisionResult
        {
            QualityAccepted = reader.GetBoolean(
                reader.GetOrdinal("QualityAccepted")),

            ReplacementPurchaseId =
                reader.IsDBNull(reader.GetOrdinal("ReplacementPurchaseId"))
                    ? null
                    : reader.GetInt32(
                        reader.GetOrdinal("ReplacementPurchaseId")),

            ReplacementSupplierId =
                reader.IsDBNull(reader.GetOrdinal("ReplacementSupplierId"))
                    ? null
                    : reader.GetInt32(
                        reader.GetOrdinal("ReplacementSupplierId")),

            ReplacementSupplierName =
                reader.IsDBNull(reader.GetOrdinal("ReplacementSupplierName"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("ReplacementSupplierName")),

            HasAlternative = reader.GetBoolean(
                reader.GetOrdinal("HasAlternative"))
        };
    }
    public async Task CompletePurchaseAsync(
    int orderId,
    int purchaseId,
    int adminUserId)
    {
        await using var con = await OpenAsync();

        await using var cmd = CreateCommand(
            con,
            "dbo.USP_Purchase_Complete");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@PurchaseId", SqlDbType.Int, purchaseId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        await cmd.ExecuteNonQueryAsync();
    }
    public async Task<List<PurchaseRecord>> GetPurchasesAsync(int orderId,int adminUserId)
    {
        var result = new List<PurchaseRecord>();

        await using var con = await OpenAsync();

        await using var cmd = CreateCommand(
            con,
            "dbo.USP_Purchase_GetByOrder");

        Add(cmd, "@OrderId", SqlDbType.Int, orderId);
        Add(cmd, "@AdminUserId", SqlDbType.Int, adminUserId);

        await using var reader = await cmd.ExecuteReaderAsync();

        var byId = new Dictionary<int, PurchaseRecord>();

        // First result set: purchases
        while (await reader.ReadAsync())
        {
            var purchase = new PurchaseRecord
            {
                PurchaseId = reader.GetInt32(
                    reader.GetOrdinal("PurchaseId")),

                OrderId = reader.GetInt32(
                    reader.GetOrdinal("OrderId")),

                SupplierId = reader.GetInt32(
                    reader.GetOrdinal("SupplierId")),

                SupplierName = reader.GetString(
                    reader.GetOrdinal("SupplierName")),

                PurchaseDate = GetDate(reader, "PurchaseDate"),

                Status = reader.GetByte(
                    reader.GetOrdinal("Status")),

                Notes = GetString(reader, "Notes"),

                CreatedAt = reader.GetDateTime(
                    reader.GetOrdinal("CreatedAt"))
            };

            byId.Add(purchase.PurchaseId, purchase);
            result.Add(purchase);
        }

        // Second result set: purchase items
        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                int purchaseIdValue = reader.GetInt32(
                    reader.GetOrdinal("PurchaseId"));

                if (!byId.TryGetValue(
                    purchaseIdValue,
                    out var purchase))
                {
                    continue;
                }

                int bidItemOrdinal = reader.GetOrdinal("BidItemId");

                purchase.Items.Add(new PurchaseItemRecord
                {
                    PurchaseItemId = reader.GetInt32(
                        reader.GetOrdinal("PurchaseItemId")),

                    OrderItemId = reader.GetInt32(
                        reader.GetOrdinal("OrderItemId")),

                    ProductName = reader.GetString(
                        reader.GetOrdinal("ProductName")),

                    UnitName = reader.GetString(
                        reader.GetOrdinal("UnitName")),

                    Quantity = reader.GetDecimal(
                        reader.GetOrdinal("Quantity")),

                    UnitCost = reader.GetDecimal(
                        reader.GetOrdinal("UnitCost")),

                    LineCost = reader.GetDecimal(
                        reader.GetOrdinal("LineCost")),

                    BidItemId = reader.IsDBNull(bidItemOrdinal)
                        ? null
                        : reader.GetInt64(bidItemOrdinal),

                    QualityNotes = GetString(reader, "QualityNotes"),

                    AttemptNumber = reader.GetInt32(
                        reader.GetOrdinal("AttemptNumber"))
                });
            }
        }

        return result;
    }
}
