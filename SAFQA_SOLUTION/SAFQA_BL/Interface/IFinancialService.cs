
using SAFQA_BL.Models.Finance;
using SAFQA_DL.Models.Finance;

namespace SAFQA_BL.Interface;

public interface IFinancialService
{
    Task<int> RecordPaymentAsync(
        int orderId, int adminUserId, RecordPaymentRequest request);

    Task DecidePaymentAsync(
        int orderId, int paymentId, int adminUserId,
        PaymentDecisionRequest request);

    Task<List<PaymentRecord>> GetPaymentsAsync(
        int orderId, int userId, bool isAdmin);

    Task<PaymentSummary?> GetPaymentSummaryAsync(
        int orderId, int userId, bool isAdmin);

    Task<int> CreatePurchaseAsync(
        int orderId, int adminUserId, PurchaseRequest request);

    Task UpdatePlannedPurchaseAsync(
        int purchaseId, int adminUserId, PurchaseRequest request);

    Task CompletePurchaseAsync(int purchaseId, int adminUserId);

    //Task<List<PurchaseRecord>> GetPurchasesAsync(int orderId, int adminUserId);

    Task<int> CreateRefundAsync(
        int orderId, int adminUserId, RefundRequest request);

    Task DecideRefundAsync(
        int orderId, int refundId, int adminUserId,
        RefundDecisionRequest request);

    Task<List<RefundRecord>> GetRefundsAsync(
        int orderId, int adminUserId);
    Task<int> CreatePurchasePlanAsync(
    int orderId,
    int adminUserId);

    Task<PurchaseDecisionResult> RecordPurchaseQualityDecisionAsync(
        int orderId,
        int purchaseId,
        int adminUserId,
        PurchaseQualityDecisionRequest request);

    Task CompletePurchaseAsync(
        int orderId,
        int purchaseId,
        int adminUserId);

    Task<List<PurchaseRecord>> GetPurchasesAsync(
        int orderId,
        int adminUserId);
}
