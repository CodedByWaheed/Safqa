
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
[Authorize]
//[Authorize(Policy = "Customer")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orderService;

    public OrdersController(IOrderService orderService)
    {
        _orderService = orderService;
    }

    private int? GetCurrentCustomerId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(userIdValue, out var userId) && userId > 0
            ? userId
            : null;
    }

    // POST: api/orders
    [HttpPost]
    [ProducesResponseType(typeof(CreateOrderResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderRequestDto request)
    {
        var customerId = GetCurrentCustomerId();

        if (customerId is null)
            return Unauthorized();

        try
        {
            var result = await _orderService.CreateOrderAsync(
                customerId.Value,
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
            return MapOrderSqlException(ex);
        }
    }

    // GET: api/orders
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyOrders([FromQuery] byte? status,[FromQuery] int page = 1,[FromQuery] int pageSize = 20)
    {
        var customerId = GetCurrentCustomerId();

        if (customerId is null)
            return Unauthorized();

        try
        {
            var orders = await _orderService.GetOrdersAsync(
                customerId.Value,
                status,
                page,
                pageSize);

            var response = new
            {
                Items = orders.Items.Select(item => new OrderListItemDto
                {
                    OrderId = item.OrderId,
                    OrderNumber = item.OrderNumber,
                    OrderStatus = item.OrderStatus,
                    CreatedAt = item.CreatedAt,
                    ItemsCount = item.ItemsCount
                }).ToList(),

                Pagination = new OrderPaginationDto
                {
                    Page = orders.Pagination.Page,
                    PageSize = orders.Pagination.PageSize,
                    TotalOrders = orders.Pagination.TotalOrders,
                    TotalPages = orders.Pagination.TotalPages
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
            return MapOrderSqlException(ex);
        }
    }

    // GET: api/orders/{orderId}
    [HttpGet("{orderId:int}")]
    [ProducesResponseType(typeof(OrderResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyOrderById(int orderId, [FromServices] IAuthorizationService authorizationService)
    {
        var customerId = GetCurrentCustomerId();

        if (customerId is null)
            return Unauthorized();

        if (orderId <= 0)
            return BadRequest(new { message = "Invalid order ID." });

        var order = await _orderService.GetOrderByIdAsync(orderId,customerId.Value);


        if (order is null)
            return NotFound();
        //we need to get the user id to check if the order is relevant to the Login user
        //delete every thing with this
        //int? internalId = await _orderService.GetUserIdByOrderIdAsync(orderId);

        //if (!internalId.HasValue)
        //    return NotFound();

        //var authresult = await authorizationService.AuthorizeAsync(User, internalId.Value, "Products");

        //if (!authresult.Succeeded)
        //    return Forbid(); // 403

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

    // GET: api/orders/{orderId}/status-history
    [HttpGet("{orderId:int}/status-history")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyOrderStatusHistory(int orderId)
    {
        var customerId = GetCurrentCustomerId();

        if (customerId is null)
            return Unauthorized();

        if (orderId <= 0)
            return BadRequest(new { message = "Invalid order ID." });

        // Verify order ownership before retrieving history.
        var order = await _orderService.GetOrderByIdAsync(
            orderId,
            customerId.Value);

        if (order is null)
            return NotFound();

        var history = await _orderService.GetStatusHistoryAsync(
            orderId,
            customerId.Value);

        var response = history.Select(item => new OrderStatusHistoryDto
        {
            OldStatus = item.OldStatus,
            NewStatus = item.NewStatus,
            ChangedAt = item.ChangedAt
        }).ToList();

        return Ok(response);
    }

    // GET: api/orders/{orderId}/invoice
    [HttpGet("{orderId:int}/invoice")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyInvoice(int orderId)
    {
        var customerId = GetCurrentCustomerId();

        if (customerId is null)
            return Unauthorized();

        if (orderId <= 0)
            return BadRequest(new { message = "Invalid order ID." });

        var invoice = await _orderService.GetCustomerInvoiceAsync(
            orderId,
            customerId.Value);

        if (invoice is null)
            return NotFound();

        return Ok(invoice);
    }

    private IActionResult MapOrderSqlException(SqlException ex)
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
