using SAFQA_DL.Models;
using SAFQA_DL.Models.Reports;

namespace SAFQA_DL.Interfaces;

public interface IAdminOperationsRepository
{
    Task<List<DeliveryModel>> GetDeliveriesAsync(
        int actorUserId,
        byte? deliveryStatus,
        DateTime? fromDate,
        DateTime? toDate,
        string? search,
        int page,
        int pageSize);

    Task<DeliveryModel?> GetDeliveryByOrderAsync(
        int orderId,
        int actorUserId);

    Task AssignDeliveryAsync(
        int orderId,
        string courierName,
        string courierPhone,
        int actorUserId,
        string ipAddress);

    Task SetDeliveryStatusAsync(
        int deliveryId,
        byte newStatus,
        string? notes,
        int actorUserId,
        string ipAddress);

    Task<OrdersTotalReportModel> GetOrdersTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<List<OrdersByStatusReportModel>> GetOrdersByStatusAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<OrdersValueReportModel> GetOrdersValueAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<PurchasesTotalReportModel> GetPurchasesTotalAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<InitialProductMarginReportModel> GetInitialProductMarginAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<List<TopProductReportModel>> GetTopProductsAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<List<PurchasesBySupplierReportModel>> GetPurchasesBySupplierAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);

    Task<RevenueBreakdownReportModel> GetRevenueBreakdownAsync(
        int actorUserId, DateTime? fromDate, DateTime? toDate);
}