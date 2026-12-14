using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SAFQA_API.DTOs.Orders;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/orders")]
//[Authorize(Policy = "Customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int? GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(userIdValue, out var userId) && userId > 0
            ? userId
            : null;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResponseDto), StatusCodes.Status201Created)]
    public async Task<IActionResult> CreateOrder(
        [FromBody] CreateOrderRequestDto request)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        try
        {
            var result = await _orderService.CreateOrderAsync(
                userId.Value,
                new CreateOrderRequestModel
                {
                    CustomerNotes = request.CustomerNotes
                });

            var response = new CreateOrderResponseDto
            {
                OrderId = result.OrderId,
                OrderNumber = result.OrderNumber,
                OrderStatus = result.OrderStatus,
                CreatedAt = result.CreatedAt
            };

            return StatusCode(
                StatusCodes.Status201Created,
                response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number is >= 51001 and <= 51006)
        {
            return MapOrderSqlError(ex);
        }
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] byte? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        try
        {
            var result = await _orderService.GetOrdersAsync(
                userId.Value, status, page, pageSize);

            var response = new
            {
                Items = result.Items.Select(item => new OrderListItemDto
                {
                    OrderId = item.OrderId,
                    OrderNumber = item.OrderNumber,
                    OrderStatus = item.OrderStatus,
                    CreatedAt = item.CreatedAt,
                    ItemsCount = item.ItemsCount
                }),
                Pagination = new OrderPaginationDto
                {
                    Page = result.Pagination.Page,
                    PageSize = result.Pagination.PageSize,
                    TotalOrders = result.Pagination.TotalOrders,
                    TotalPages = result.Pagination.TotalPages
                }
            };

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number is >= 51001 and <= 51006)
        {
            return MapOrderSqlError(ex);
        }
    }

    [HttpGet("{orderId:int}")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetOrderById(int orderId)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        if (orderId <= 0)
            return BadRequest(new { message = "Invalid order ID." });

        var order = await _orderService.GetOrderByIdAsync(
            orderId, userId.Value);

        if (order is null)
            return NotFound();

        var response = new OrderResponseDto
        {
            OrderId = order.OrderId,
            OrderNumber = order.OrderNumber,
            OrderStatus = order.OrderStatus,

            CustomerNotes = order.CustomerNotes,

            DeliveryCity = order.DeliveryCity,
            DeliveryArea = order.DeliveryArea,
            DeliveryAddress = order.DeliveryAddress,
            DeliveryNotes = order.DeliveryNotes,

            RequiredAdvanceAmount = order.RequiredAdvanceAmount,

            CreatedAt = order.CreatedAt,
            UpdatedAt = order.UpdatedAt,

            Items = order.Items.Select(item => new OrderItemResponseDto
            {
                OrderItemId = item.OrderItemId,
                ProductId = item.ProductId,
                ProductName = item.ProductName,
                UnitName = item.UnitName,
                RequestedQuantity = item.RequestedQuantity,
                ConfirmedQuantity = item.ConfirmedQuantity,
                ItemStatus = item.ItemStatus
            }).ToList()
        };

        return Ok(response);
    }

    [HttpGet("{orderId:int}/status-history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetStatusHistory(int orderId)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        if (orderId <= 0)
            return BadRequest(new { message = "Invalid order ID." });

        /*
          First verify ownership.
          An empty history can be valid, so we must not use the history
          result alone to decide whether the order exists.
        */
        var order = await _orderService.GetOrderByIdAsync(
            orderId, userId.Value);

        if (order is null)
            return NotFound();

        var history = await _orderService.GetStatusHistoryAsync(
            orderId, userId.Value);

        var response = history.Select(item => new OrderStatusHistoryDto
        {
            OldStatus = item.OldStatus,
            NewStatus = item.NewStatus,
            ChangedAt = item.ChangedAt
        });

        return Ok(response);
    }

    private IActionResult MapOrderSqlError(SqlException ex)
    {
        return ex.Number switch
        {
            51001 => NotFound(new { message = ex.Message }),
            51002 => BadRequest(new { message = ex.Message }),
            51003 => Conflict(new { message = ex.Message }),
            51004 => BadRequest(new { message = ex.Message }),
            51005 => BadRequest(new { message = ex.Message }),
            51006 => BadRequest(new { message = ex.Message }),
            _ => StatusCode(
                StatusCodes.Status500InternalServerError,
                new { message = "An unexpected error occurred." })
        };
    }
}