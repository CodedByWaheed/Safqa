
using Microsoft.Data.SqlClient;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Finance;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models.Finance;
using System.Text.Json;

namespace SAFQA_BL.Services;

public class FinancialService : IFinancialService
{
    private readonly IFinancialRepository _repository;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public FinancialService(IFinancialRepository repository)
    {
        _repository = repository;
    }

    public async Task<int> RecordPaymentAsync(
        int orderId, int adminUserId, RecordPaymentRequest request)
    {
        if (orderId <= 0 || adminUserId <= 0)
            throw new ArgumentException("Invalid order or admin ID.");

        if (request == null || request.Amount <= 0)
            throw new ArgumentException("Payment amount must be greater than zero.");

        if (!Enum.IsDefined(typeof(PaymentType), request.PaymentType))
            throw new ArgumentException("Invalid payment type.");

        if (!Enum.IsDefined(typeof(PaymentMethod), request.PaymentMethod))
            throw new ArgumentException("Invalid payment method.");

        if (request.TransactionReference?.Length > 100 ||
            request.Notes?.Length > 500)
            throw new ArgumentException("Payment text fields exceed allowed length.");
        try
        {

            return await _repository.RecordPaymentAsync(
                orderId,
                adminUserId,
                request.PaymentType,
                request.PaymentMethod,
                request.Amount,
                request.TransactionReference,
                request.Notes,
                request.PaidAt);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task DecidePaymentAsync(
        int orderId, int paymentId, int adminUserId,
        PaymentDecisionRequest request)
    {
        if (orderId <= 0 || paymentId <= 0 || adminUserId <= 0)
            throw new ArgumentException("Invalid identifiers.");

        if (request == null)
            throw new ArgumentNullException(nameof(request));

        if (!request.Approved &&
            string.IsNullOrWhiteSpace(request.RejectionReason))
            throw new ArgumentException("Rejection reason is required.");

        if (request.RejectionReason?.Length > 500)
            throw new ArgumentException("Rejection reason is too long.");
        try
        {

            return _repository.DecidePaymentAsync(
                orderId, paymentId, adminUserId,
                request.Approved, request.RejectionReason);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task<List<PaymentRecord>> GetPaymentsAsync(
        int orderId, int userId, bool isAdmin)
    {
        ValidateIds(orderId, userId);
        return _repository.GetPaymentsAsync(orderId, userId, isAdmin);
    }

    public Task<PaymentSummary?> GetPaymentSummaryAsync(
        int orderId, int userId, bool isAdmin)
    {
        ValidateIds(orderId, userId);
        return _repository.GetPaymentSummaryAsync(orderId, userId, isAdmin);
    }

    public async Task<int> CreatePurchaseAsync(
        int orderId, int adminUserId, PurchaseRequest request)
    {
        ValidateIds(orderId, adminUserId);
        ValidatePurchase(request);

        string json = JsonSerializer.Serialize(request.Items, JsonOptions);
        try
        {

            return await _repository.CreatePurchaseAsync(
                orderId, adminUserId, request.SupplierId,
                json, request.Notes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task UpdatePlannedPurchaseAsync(
        int purchaseId, int adminUserId, PurchaseRequest request)
    {
        ValidateIds(purchaseId, adminUserId);
        ValidatePurchase(request);

        string json = JsonSerializer.Serialize(request.Items, JsonOptions);

        try
        {

            await _repository.UpdatePlannedPurchaseAsync(
                purchaseId, adminUserId, request.SupplierId,
                json, request.Notes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task CompletePurchaseAsync(int purchaseId, int adminUserId)
    {
        ValidateIds(purchaseId, adminUserId);
        try
        {

            return _repository.CompletePurchaseAsync(purchaseId, adminUserId);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    //public Task<List<PurchaseRecord>> GetPurchasesAsync(
    //    int orderId, int adminUserId)
    //{
    //    ValidateIds(orderId, adminUserId);
    //    return _repository.GetPurchasesAsync(orderId, adminUserId);
    //}

    public async Task<int> CreateRefundAsync(
        int orderId, int adminUserId, RefundRequest request)
    {
        ValidateIds(orderId, adminUserId);

        if (request == null ||
            request.PaymentId <= 0 ||
            request.Amount <= 0 ||
            string.IsNullOrWhiteSpace(request.RefundReason))
            throw new ArgumentException("Invalid refund data.");

        if (request.RefundReason.Length > 500 ||
            request.Notes?.Length > 500)
            throw new ArgumentException("Refund text fields are too long.");
        try
        {

            return await _repository.CreateRefundAsync(
                orderId, request.PaymentId, adminUserId,
                request.Amount, request.RefundReason, request.Notes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task DecideRefundAsync(
        int orderId, int refundId, int adminUserId,
        RefundDecisionRequest request)
    {
        ValidateIds(orderId, adminUserId);

        if (refundId <= 0 || request == null)
            throw new ArgumentException("Invalid refund decision.");

        if (!request.Approved &&
            string.IsNullOrWhiteSpace(request.RejectionReason))
            throw new ArgumentException("Refund rejection reason is required.");

        if (request.RejectionReason?.Length > 500 ||
            request.TransactionReference?.Length > 100 ||
            request.Notes?.Length > 500)
            throw new ArgumentException("Refund decision fields are too long.");
        try
        {

            return _repository.DecideRefundAsync(
                orderId, refundId, adminUserId,
                request.Approved, request.RejectionReason,
                request.TransactionReference, request.Notes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public Task<List<RefundRecord>> GetRefundsAsync(
        int orderId, int adminUserId)
    {
        ValidateIds(orderId, adminUserId);
        return _repository.GetRefundsAsync(orderId, adminUserId);
    }
    public async Task<int> CreatePurchasePlanAsync(
    int orderId,
    int adminUserId)
    {
        ValidateIds(orderId, adminUserId);

        try
        {
            return await _repository.CreatePurchasePlanAsync(
                orderId,
                adminUserId);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }
    public async Task<PurchaseDecisionResult>
    RecordPurchaseQualityDecisionAsync(
        int orderId,
        int purchaseId,
        int adminUserId,
        PurchaseQualityDecisionRequest request)
    {
        ValidateIds(orderId, adminUserId);

        if (purchaseId <= 0 || request is null)
            throw new ArgumentException(
                "Invalid purchase quality decision.");

        if (!request.QualityAccepted &&
            string.IsNullOrWhiteSpace(request.Notes))
        {
            throw new ArgumentException(
                "A rejection reason is required when quality is not accepted.");
        }

        if (request.Notes?.Length > 500)
            throw new ArgumentException(
                "Quality notes cannot exceed 500 characters.");

        try
        {
            return await _repository.RecordPurchaseQualityDecisionAsync(
                orderId,
                purchaseId,
                adminUserId,
                request.QualityAccepted,
                request.Notes?.Trim());
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }
    public async Task CompletePurchaseAsync(
    int orderId,
    int purchaseId,
    int adminUserId)
    {
        ValidateIds(orderId, adminUserId);

        if (purchaseId <= 0)
            throw new ArgumentException("Invalid purchase ID.");

        try
        {
            await _repository.CompletePurchaseAsync(
                orderId,
                purchaseId,
                adminUserId);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }
    public Task<List<PurchaseRecord>> GetPurchasesAsync(
    int orderId,
    int adminUserId)
    {
        ValidateIds(orderId, adminUserId);

        return _repository.GetPurchasesAsync(
            orderId,
            adminUserId);
    }

    private static void ValidatePurchase(PurchaseRequest request)
    {
        if (request == null || request.SupplierId <= 0)
            throw new ArgumentException("Invalid supplier.");

        if (request.Items == null || request.Items.Count == 0)
            throw new ArgumentException("At least one purchase item is required.");

        if (request.Notes?.Length > 1000)
            throw new ArgumentException("Purchase notes are too long.");

        if (request.Items.Any(x =>
            x.OrderItemId <= 0 || x.Quantity <= 0 || x.UnitCost < 0))
            throw new ArgumentException("Invalid purchase item.");

        if (request.Items.Select(x => x.OrderItemId).Distinct().Count()
            != request.Items.Count)
            throw new ArgumentException("Duplicate order item IDs are not allowed.");
    }

    private static void ValidateIds(int first, int second)
    {
        if (first <= 0 || second <= 0)
            throw new ArgumentException("Invalid identifiers.");
    }
}
