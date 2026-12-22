using SAFQA_BL.Models;
using SAFQA_BL.Models.Orders.Admin;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Orders.Admin;

namespace SAFQA_BL.Interface;

public interface IOrderService
{
    Task<CreateOrderResultModel> CreateOrderAsync(
        int userId,
        CreateOrderRequestModel request);

    Task<OrderListResponseModel> GetOrdersAsync(
        int userId,
        byte? status,
        int page,
        int pageSize);

    Task<OrderModel?> GetOrderByIdAsync(
        int orderId,
        int userId);

    Task<int?> GetUserIdByOrderIdAsync(int OrderId);

    Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(int orderId,int userId);


    Task<List<AdminOrderListItem>> GetAdminOrdersAsync(
       string? search, byte? status, int page, int pageSize);

    Task<OrderDetails?> GetAdminOrderDetailsAsync(int orderId);

    Task SetAvailabilityAsync(
        int orderId, List<AvailabilityItemRequest> items);

    Task SetItemDecisionAsync(
        int orderId, List<ItemDecisionRequest> items, int adminUserId);

    Task SetPricingAsync(int orderId, PricingRequest request);

    Task RecordCustomerApprovalAsync(
        int orderId,
        CustomerApprovalRequest request,
        int adminUserId);

    Task CreateOrderNoteAsync(int orderId, int userId, string note);

    Task<List<OrderNoteDetails>> GetOrderNotesAsync(
        int orderId, int page, int pageSize);

    Task DecideCancellationAsync(
        int orderId,
        CancellationDecisionRequest request,
        int adminUserId);

    Task<List<OrderStatusHistoryItem>> GetStatusHistoryAsync(int orderId);

    Task<List<CustomerOrderListItem>> GetCustomerOrdersAsync(
        int userId, int page, int pageSize);

    Task<CustomerOrderDetails?> GetCustomerOrderDetailsAsync(
        int orderId, int userId);

    Task<InvoiceDetails?> GetAdminInvoiceAsync(int orderId);

    Task<InvoiceDetails?> GetCustomerInvoiceAsync(int orderId, int userId);


}