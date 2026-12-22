using SAFQA_DL.Models;
using SAFQA_DL.Models.Orders.Admin;

namespace SAFQA_DL.Interfaces;

public interface IOrderRepository
{
    Task<CreateOrderResultModel> CreateOrderAsync(
        int userId,
        string? customerNotes);

    Task<(List<OrderListItemModel> Items, int TotalOrders)> GetOrdersAsync(
        int userId,
        byte? status,
        int page,
        int pageSize);

    Task<OrderModel?> GetOrderByIdAsync(
        int orderId,
        int userId);

    Task<int?> GetUserIdByOrderIdAsync(int OrderId);
    
    Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(
        int orderId,
        int userId);

    Task<List<AdminOrderListItem>> GetAdminOrdersAsync(
       string? search, byte? status, int page, int pageSize);

    Task<OrderDetails?> GetAdminOrderDetailsAsync(int orderId);

    Task SetAvailabilityAsync(int orderId, string itemsJson);

    Task SetItemDecisionAsync(int orderId, string itemsJson, int adminUserId);

    Task SetPricingAsync(
        int orderId,
        string itemsJson,
        decimal deliveryFee,
        decimal requiredAdvanceAmount);

    Task RecordCustomerApprovalAsync(
        int orderId,
        bool approved,
        int adminUserId,
        string sellerName,
        string? notes);

    Task CreateOrderNoteAsync(int orderId, int userId, string note);

    Task<List<OrderNoteDetails>> GetOrderNotesAsync(
        int orderId, int page, int pageSize);

    Task DecideCancellationAsync(
        int orderId,
        bool approved,
        int adminUserId,
        string reason,
        byte purchasedStatus,
        byte plannedStatus,
        byte cancelledStatus);

    Task<List<OrderStatusHistoryItem>> GetStatusHistoryAsync(int orderId);

    Task<List<CustomerOrderListItem>> GetCustomerOrdersAsync(
        int userId, int page, int pageSize);

    Task<CustomerOrderDetails?> GetCustomerOrderDetailsAsync(
        int orderId, int userId);

    Task<InvoiceDetails?> GetAdminInvoiceAsync(int orderId);

    Task<InvoiceDetails?> GetCustomerInvoiceAsync(int orderId, int userId);
}