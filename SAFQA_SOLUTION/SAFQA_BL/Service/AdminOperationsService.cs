using SAFQA_BL.Interface;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;

namespace SAFQA_BL.Services;

public class AdminOperationsService : IAdminOperationsService
{
    private readonly IAdminOperationsRepository _repository;

    public AdminOperationsService(IAdminOperationsRepository repository)
    {
        _repository = repository;
    }

    private static void ValidateActor(int actorUserId)
    {
        if (actorUserId <= 0)
            throw new ArgumentException("Invalid admin identity.");
    }

    private static void ValidatePeriod(DateTime? fromDate, DateTime? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value.Date > toDate.Value.Date)
        {
            throw new ArgumentException(
                "FromDate cannot be after ToDate.");
        }
    }

    private static void ValidatePage(int page, int pageSize)
    {
        if (page < 1)
            throw new ArgumentException("Page must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException("PageSize must be between 1 and 100.");
    }

    public Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId, byte? status, DateTime? fromDate,
        DateTime? toDate, string? search, int page, int pageSize)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        ValidatePage(page, pageSize);

        if (status.HasValue && (status < 1 || status > 6))
            throw new ArgumentException("Invalid delivery status.");

        search = string.IsNullOrWhiteSpace(search)
            ? null
            : search.Trim();

        return _repository.GetDeliveriesAsync(
            actorUserId, status, fromDate, toDate,
            search, page, pageSize);
    }

    public Task<DeliveryModel?> GetDeliveryByOrderAsync(
        int orderId, int actorUserId)
    {
        ValidateActor(actorUserId);

        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return _repository.GetDeliveryByOrderAsync(orderId, actorUserId);
    }

    public Task AssignDeliveryAsync(
        int orderId, string courierName, string courierPhone,
        int actorUserId, string ipAddress)
    {
        ValidateActor(actorUserId);

        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (string.IsNullOrWhiteSpace(courierName) ||
            courierName.Trim().Length > 150)
            throw new ArgumentException("Valid courier name is required.");

        if (string.IsNullOrWhiteSpace(courierPhone) ||
            courierPhone.Trim().Length > 20)
            throw new ArgumentException("Valid courier phone is required.");

        return _repository.AssignDeliveryAsync(
            orderId, courierName.Trim(), courierPhone.Trim(),
            actorUserId, ipAddress);
    }

    public Task SetDeliveryStatusAsync(
        int deliveryId, byte status, string? notes,
        int actorUserId, string ipAddress)
    {
        ValidateActor(actorUserId);

        if (deliveryId <= 0)
            throw new ArgumentException("Invalid delivery ID.");

        if (status is not (3 or 4 or 5 or 6))
            throw new ArgumentException("Invalid delivery status transition.");

        if (status == 5 && string.IsNullOrWhiteSpace(notes))
            throw new ArgumentException(
                "Notes are required when delivery fails.");

        if (notes?.Length > 500)
            throw new ArgumentException(
                "Notes cannot exceed 500 characters.");

        return _repository.SetDeliveryStatusAsync(
            deliveryId, status,
            string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
            actorUserId, ipAddress);
    }

    public Task<OrdersTotalReportModel> GetOrdersTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetOrdersTotalAsync(actorUserId, fromDate, toDate);
    }

    public Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetOrdersByStatusAsync(actorUserId, fromDate, toDate);
    }

    public Task<OrdersValueReportModel> GetOrdersValueAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetOrdersValueAsync(actorUserId, fromDate, toDate);
    }

    public Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetPurchasesTotalAsync(actorUserId, fromDate, toDate);
    }

    public Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetInitialProductMarginAsync(actorUserId, fromDate, toDate);
    }

    public Task<List<TopProductReportModel>> GetTopProductsAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetTopProductsAsync(actorUserId, fromDate, toDate);
    }

    public Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetPurchasesBySupplierAsync(actorUserId, fromDate, toDate);
    }

    public Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate)
    {
        ValidateActor(actorUserId);
        ValidatePeriod(fromDate, toDate);
        return _repository.GetRevenueBreakdownAsync(actorUserId, fromDate, toDate);
    }
}