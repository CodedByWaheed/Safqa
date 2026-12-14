using SAFQA_BL.Models;
using SAFQA_DL.Models;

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

    Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(
        int orderId,
        int userId);
}