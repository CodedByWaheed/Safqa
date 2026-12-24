using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Orders;
using SAFQA_API.DTOs.Orders.Admin;
using SAFQA_BL.Interface;
using SAFQA_BL.Interfaces;
using SAFQA_BL.Models.Orders;
using SAFQA_BL.Models.Orders.Admin;
using System.Security.Claims;
using System.ComponentModel;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api/admin/orders")]
[Authorize(Roles = "2,3")]
public class AdminOrdersController : ControllerBase
{
    private readonly IOrderService _orderService;
    private readonly IConfiguration _configuration;

    public AdminOrdersController(
        IOrderService orderService,
        IConfiguration configuration)
    {
        _orderService = orderService;
        _configuration = configuration;
    }

    private int GetCurrentUserId()
    {
        string? value =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("UserId");

        if (!int.TryParse(value, out int userId))
            throw new UnauthorizedAccessException("User ID claim is missing.");

        return userId;
    }

    [HttpGet]
    public async Task<IActionResult> GetOrders(
        [FromQuery] string? search,
        [FromQuery] byte? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var orders = await _orderService.GetAdminOrdersAsync(
            search, status, page, pageSize);

        int totalCount = orders.FirstOrDefault()?.TotalCount ?? 0;

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            items = orders
        });
    }

    [HttpGet("{orderId:int}")]
    public async Task<IActionResult> GetOrderDetails(int orderId)
    {
        var order = await _orderService.GetAdminOrderDetailsAsync(orderId);

        if (order == null)
            return NotFound();

        return Ok(order);
    }


    /// <summary>
    /// DEPRECATED: Use Supplier Bidding for bidding-enabled orders.
    /// Still supported for legacy/manual fallback.
    /// </summary>
    [Obsolete("Deprecated: use the Supplier Bidding quote workflow.This endpoint remains available for legacy/manual orders.")]
    [HttpPut("{orderId:int}/items/availability")]
    public async Task<IActionResult> SetAvailability(int orderId,[FromBody] AvailabilityRequestDto request)
    {
        var items = request.Items.Select(x => new AvailabilityItemRequest
        {
            OrderItemId = x.OrderItemId,
            AvailableQuantity = x.AvailableQuantity,
            Notes = x.Notes
        }).ToList();

        await _orderService.SetAvailabilityAsync(orderId, items);

        return NoContent();
    }
    
    [Obsolete("Deprecated: use the Supplier Bidding quote workflow.This endpoint remains available for legacy/manual orders.")]
    [HttpPut("{orderId:int}/items/decision")]
    public async Task<IActionResult> SetItemDecision(int orderId,[FromBody] ItemDecisionRequestDto request)
    {
        var items = request.Items.Select(x => new ItemDecisionRequest
        {
            OrderItemId = x.OrderItemId,
            Decision = x.Decision
        }).ToList();

        await _orderService.SetItemDecisionAsync(
            orderId, items, GetCurrentUserId());

        return NoContent();
    }

    
    [Obsolete("Deprecated: use the Supplier Bidding quote workflow.This endpoint remains available for legacy/manual orders.")]    
    [HttpPut("{orderId:int}/pricing")]
    public async Task<IActionResult> SetPricing(int orderId,[FromBody] PricingRequestDto request)
    {
        var pricingRequest = new PricingRequest
        {
            Items = request.Items.Select(x => new PricingItemRequest
            {
                OrderItemId = x.OrderItemId,
                UnitSellingPrice = x.UnitSellingPrice
            }).ToList(),

            DeliveryFee = request.DeliveryFee,
            RequiredAdvanceAmount = request.RequiredAdvanceAmount
        };

        await _orderService.SetPricingAsync(orderId, pricingRequest);

        return NoContent();
    }
    [Obsolete("Deprecated: use the Supplier Bidding quote workflow.This endpoint remains available for legacy/manual orders.")]
    [HttpPut("{orderId:int}/customer-approval")]
    public async Task<IActionResult> RecordCustomerApproval(int orderId,[FromBody] CustomerApprovalDto request)
    {
        await _orderService.RecordCustomerApprovalAsync(
            orderId,
            new CustomerApprovalRequest
            {
                Approved = request.Approved,
                Notes = request.Notes
            },
            GetCurrentUserId());

        return NoContent();
    }

    [HttpPost("{orderId:int}/notes")]
    public async Task<IActionResult> CreateNote(int orderId,
[FromBody] CreateOrderNoteDto request)
    {
        await _orderService.CreateOrderNoteAsync(
            orderId,
            GetCurrentUserId(),
            request.Note);

        return NoContent();
    }

    [HttpGet("{orderId:int}/notes")]
    public async Task<IActionResult> GetNotes(
        int orderId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var notes = await _orderService.GetOrderNotesAsync(
            orderId, page, pageSize);

        int totalCount = notes.FirstOrDefault()?.TotalCount ?? 0;

        return Ok(new
        {
            page,
            pageSize,
            totalCount,
            items = notes
        });
    }

    [HttpPut("{orderId:int}/cancellation")]
    public async Task<IActionResult> DecideCancellation(
        int orderId,
        [FromBody] CancellationDecisionDto request)
    {
        await _orderService.DecideCancellationAsync(
            orderId,
            new CancellationDecisionRequest
            {
                Approved = request.Approved,
                Reason = request.Reason
            },
            GetCurrentUserId());

        return NoContent();
    }

    [HttpGet("{orderId:int}/status-history")]
    public async Task<IActionResult> GetStatusHistory(int orderId)
    {
        var history = await _orderService.GetStatusHistoryAsync(orderId);
        return Ok(history);
    }

    [HttpGet("{orderId:int}/invoice")]
    public async Task<IActionResult> GetInvoice(int orderId)
    {
        var invoice = await _orderService.GetAdminInvoiceAsync(orderId);

        if (invoice == null)
            return NotFound();

        return Ok(invoice);
    }
}