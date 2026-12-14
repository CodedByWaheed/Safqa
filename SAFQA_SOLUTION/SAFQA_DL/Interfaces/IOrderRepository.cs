using SAFQA_DL.Models;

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

    Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(
        int orderId,
        int userId);
}