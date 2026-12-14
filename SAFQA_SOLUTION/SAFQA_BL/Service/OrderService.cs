using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    private static readonly byte[] AllowedStatuses =
        [1, 2, 3, 4, 6, 7, 8, 9, 10];

    public OrderService(IOrderRepository orderRepository)
    {
        _orderRepository = orderRepository;
    }

    public async Task<CreateOrderResultModel> CreateOrderAsync(
        int userId,
        CreateOrderRequestModel request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        if (request.CustomerNotes?.Length > 500)
            throw new ArgumentException(
                "Customer notes cannot exceed 500 characters.");

        return await _orderRepository.CreateOrderAsync(
            userId,
            request.CustomerNotes);
    }

    public async Task<OrderListResponseModel> GetOrdersAsync(
        int userId,
        byte? status,
        int page,
        int pageSize)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        if (status.HasValue && !AllowedStatuses.Contains(status.Value))
            throw new ArgumentException("Invalid order status.");

        if (page < 1)
            throw new ArgumentException("Page must be greater than zero.");

        if (pageSize < 1 || pageSize > 100)
            throw new ArgumentException(
                "Page size must be between 1 and 100.");

        var (items, totalOrders) =
            await _orderRepository.GetOrdersAsync(
                userId, status, page, pageSize);

        return new OrderListResponseModel
        {
            Items = items,
            Pagination = new OrderPaginationModel
            {
                Page = page,
                PageSize = pageSize,
                TotalOrders = totalOrders
            }
        };
    }

    public Task<OrderModel?> GetOrderByIdAsync(
        int orderId,
        int userId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        return _orderRepository.GetOrderByIdAsync(orderId, userId);
    }

    public Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(
        int orderId,
        int userId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        return _orderRepository.GetStatusHistoryAsync(orderId, userId);
    }
}