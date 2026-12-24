
using SAFQA_DL.Models.Finance;

namespace SAFQA_DL.Interfaces;

public interface IFinancialRepository
{
    Task<int> RecordPaymentAsync(
        int orderId, int adminUserId,
        byte paymentType, byte paymentMethod,
        decimal amount, string? transactionReference,
        string? notes, DateTime? paidAt);

    Task DecidePaymentAsync(
        int orderId, int paymentId, int adminUserId,
        bool approved, string? rejectionReason);

    Task<List<PaymentRecord>> GetPaymentsAsync(
        int orderId, int userId, bool isAdmin);

    Task<PaymentSummary?> GetPaymentSummaryAsync(
        int orderId, int userId, bool isAdmin);

    Task<int> CreatePurchaseAsync(
        int orderId, int adminUserId, int supplierId,
        string itemsJson, string? notes);

    Task UpdatePlannedPurchaseAsync(
        int purchaseId, int adminUserId, int supplierId,
        string itemsJson, string? notes);

    Task CompletePurchaseAsync(int purchaseId, int adminUserId);

    //Task<List<PurchaseRecord>> GetPurchasesAsync(
    //    int orderId, int adminUserId);

    Task<int> CreateRefundAsync(
        int orderId, int paymentId, int adminUserId,
        decimal amount, string reason, string? notes);

    Task DecideRefundAsync(
        int orderId, int refundId, int adminUserId,
        bool approved, string? rejectionReason,
        string? transactionReference, string? notes);

    Task<List<RefundRecord>> GetRefundsAsync(
        int orderId, int adminUserId);
    Task<int> CreatePurchasePlanAsync(
    int orderId,
    int adminUserId);

    Task<PurchaseDecisionResult> RecordPurchaseQualityDecisionAsync(
        int orderId,
        int purchaseId,
        int adminUserId,
        bool qualityAccepted,
        string? qualityNotes);

    Task CompletePurchaseAsync(
        int orderId,
        int purchaseId,
        int adminUserId);

    Task<List<PurchaseRecord>> GetPurchasesAsync(
        int orderId,
        int adminUserId);
}
