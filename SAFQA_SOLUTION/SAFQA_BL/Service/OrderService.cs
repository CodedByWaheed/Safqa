using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;
using SAFQA_BL.Models.Orders.Admin;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;
using SAFQA_DL.Models.Orders.Admin;
using System.Text.Json;

namespace SAFQA_BL.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;

    private readonly IConfiguration _configuration;
    private static readonly byte[] AllowedStatuses = [1, 2, 3, 4, 6, 7, 8, 9, 10];

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public OrderService(IOrderRepository orderRepository, IConfiguration configuration)
    {
        _orderRepository = orderRepository;
        _configuration = configuration;
    }

    public async Task<CreateOrderResultModel> CreateOrderAsync(int userId,CreateOrderRequestModel request)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        if (request.CustomerNotes?.Length > 500)
            throw new ArgumentException(
                "Customer notes cannot exceed 500 characters.");
        try
        {

        return await _orderRepository.CreateOrderAsync(userId,request.CustomerNotes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task<OrderListResponseModel> GetOrdersAsync(int userId,byte? status,int page,int pageSize)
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
    public async Task<int?> GetUserIdByOrderIdAsync(int OrderId)
    {
        if (OrderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return await _orderRepository.GetUserIdByOrderIdAsync(OrderId);
    }

    public Task<OrderModel?> GetOrderByIdAsync(int orderId,int userId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        return _orderRepository.GetOrderByIdAsync(orderId, userId);
    }

    public Task<List<OrderStatusHistoryModel>> GetStatusHistoryAsync(int orderId,int userId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (userId <= 0)
            throw new ArgumentException("Invalid customer identity.");

        return _orderRepository.GetStatusHistoryAsync(orderId, userId);
    }

    private static void ValidatePagination(int page, int pageSize)
    {
        if (page < 1)
            throw new ArgumentException("Page number must be greater than zero.");

        if (pageSize < 1 )
            throw new ArgumentException("Page size must be bigger than 1.");
    }


    public async Task<List<AdminOrderListItem>> GetAdminOrdersAsync(
       string? search, byte? status, int page, int pageSize)
    {
        ValidatePagination(page, pageSize);

        return await _orderRepository.GetAdminOrdersAsync(
            search, status, page, pageSize);
    }

    public async Task<OrderDetails?> GetAdminOrderDetailsAsync(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return await _orderRepository.GetAdminOrderDetailsAsync(orderId);
    }

    public async Task SetAvailabilityAsync(
        int orderId, List<AvailabilityItemRequest> items)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (items == null || items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        if (items.Any(x =>
            x.OrderItemId <= 0 ||
            x.AvailableQuantity < 0 ||
            x.Notes?.Length > 500))
        {
            throw new ArgumentException("Invalid availability item data.");
        }

        if (items.Select(x => x.OrderItemId).Distinct().Count() != items.Count)
            throw new ArgumentException("Duplicate order item IDs are not allowed.");

        string json = JsonSerializer.Serialize(items, JsonOptions);
        try
        {

            await _orderRepository.SetAvailabilityAsync(orderId, json);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task SetItemDecisionAsync(
        int orderId,
        List<ItemDecisionRequest> items,
        int adminUserId)
    {
        if (orderId <= 0 || adminUserId <= 0)
            throw new ArgumentException("Invalid order or admin ID.");

        if (items == null || items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        foreach (var item in items)
        {
            if (item.OrderItemId <= 0)
                throw new ArgumentException("Invalid order item ID.");

            if (item.Decision is not ("Confirmed" or "Cancelled"))
                throw new ArgumentException(
                    "Decision must be Confirmed or Cancelled.");
        }

        if (items.Select(x => x.OrderItemId).Distinct().Count() != items.Count)
            throw new ArgumentException("Duplicate order item IDs are not allowed.");

        string json = JsonSerializer.Serialize(items, JsonOptions);
        try
        {

            await _orderRepository.SetItemDecisionAsync(orderId, json, adminUserId);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task SetPricingAsync(int orderId, PricingRequest request)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        if (request == null || request.Items == null || request.Items.Count == 0)
            throw new ArgumentException("At least one pricing item is required.");

        if (request.DeliveryFee < 0 || request.RequiredAdvanceAmount < 0)
            throw new ArgumentException("Amounts cannot be negative.");

        if (request.Items.Any(x =>
            x.OrderItemId <= 0 || x.UnitSellingPrice < 0))
        {
            throw new ArgumentException("Invalid pricing item data.");
        }

        if (request.Items.Select(x => x.OrderItemId).Distinct().Count()
            != request.Items.Count)
        {
            throw new ArgumentException("Duplicate order item IDs are not allowed.");
        }

        string json = JsonSerializer.Serialize(request.Items, JsonOptions);
        try
        {

            await _orderRepository.SetPricingAsync(orderId,json,request.DeliveryFee,request.RequiredAdvanceAmount);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task RecordCustomerApprovalAsync(
        int orderId,
        CustomerApprovalRequest request,
        int adminUserId)
    {
        if (orderId <= 0 || adminUserId <= 0)
            throw new ArgumentException("Invalid order or admin ID.");

        if (request == null)
            throw new ArgumentNullException(nameof(request));

        if (request.Notes?.Length > 500)
            throw new ArgumentException("Notes cannot exceed 500 characters.");

        if (!request.Approved &&
            string.IsNullOrWhiteSpace(request.Notes))
        {
            throw new ArgumentException(
                "A reason is required when the customer rejects the quote.");
        }

        string sellerName =_configuration["Orders:SellerName"] ?? throw new InvalidOperationException("Orders:SellerName is missing from configuration.");
        try
        {

            await _orderRepository.RecordCustomerApprovalAsync(orderId,request.Approved,adminUserId,sellerName,request.Notes);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task CreateOrderNoteAsync(int orderId, int userId, string note)
    {
        if (orderId <= 0 || userId <= 0)
            throw new ArgumentException("Invalid order or user ID.");

        if (string.IsNullOrWhiteSpace(note))
            throw new ArgumentException("Note is required.");

        if (note.Length > 1000)
            throw new ArgumentException("Note cannot exceed 1000 characters.");
        try
        {

            await _orderRepository.CreateOrderNoteAsync(orderId, userId, note);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    public async Task<List<OrderNoteDetails>> GetOrderNotesAsync(
        int orderId, int page, int pageSize)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        ValidatePagination(page, pageSize);

        return await _orderRepository.GetOrderNotesAsync(
            orderId, page, pageSize);
    }

    public async Task DecideCancellationAsync(
        int orderId,
        CancellationDecisionRequest request,
        int adminUserId)
    {
        if (orderId <= 0 || adminUserId <= 0)
            throw new ArgumentException("Invalid order or admin ID.");

        if (request == null || string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("Cancellation reason is required.");

        if (request.Reason.Length > 500)
            throw new ArgumentException(
                "Cancellation reason cannot exceed 500 characters.");

        byte purchasedStatus = GetPurchaseStatus("Purchased");
        byte plannedStatus = GetPurchaseStatus("Planned");
        byte cancelledStatus = GetPurchaseStatus("Cancelled");
        try
        {

        await _orderRepository.DecideCancellationAsync(
            orderId,
            request.Approved,
            adminUserId,
            request.Reason,
            purchasedStatus,
            plannedStatus,
            cancelledStatus);
        }
        catch (SqlException ex)
        {
            var mappedException = SqlExceptionMapper.Map(ex);

            if (mappedException is not null)
                throw mappedException;

            throw;
        }
    }

    private byte GetPurchaseStatus(string key)
    {
        string? value = _configuration[$"PurchaseStatuses:{key}"];

        if (!byte.TryParse(value, out byte status))
        {
            throw new InvalidOperationException(
                $"PurchaseStatuses:{key} is missing or invalid.");
        }

        return status;
    }

    public async Task<List<OrderStatusHistoryItem>> GetStatusHistoryAsync(
        int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return await _orderRepository.GetStatusHistoryAsync(orderId);
    }

    public async Task<List<CustomerOrderListItem>> GetCustomerOrdersAsync(
        int userId, int page, int pageSize)
    {
        if (userId <= 0)
            throw new ArgumentException("Invalid user ID.");

        ValidatePagination(page, pageSize);

        return await _orderRepository.GetCustomerOrdersAsync(
            userId, page, pageSize);
    }

    public async Task<CustomerOrderDetails?> GetCustomerOrderDetailsAsync(
        int orderId, int userId)
    {
        if (orderId <= 0 || userId <= 0)
            throw new ArgumentException("Invalid order or user ID.");

        return await _orderRepository.GetCustomerOrderDetailsAsync(
            orderId, userId);
    }

    public async Task<InvoiceDetails?> GetAdminInvoiceAsync(int orderId)
    {
        if (orderId <= 0)
            throw new ArgumentException("Invalid order ID.");

        return await _orderRepository.GetAdminInvoiceAsync(orderId);
    }

    public async Task<InvoiceDetails?> GetCustomerInvoiceAsync(
        int orderId, int userId)
    {
        if (orderId <= 0 || userId <= 0)
            throw new ArgumentException("Invalid order or user ID.");

        return await _orderRepository.GetCustomerInvoiceAsync(orderId, userId);
    }


}