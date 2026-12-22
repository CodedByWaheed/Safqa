
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Finance;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Finance;
using System.Security.Claims;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Authorize(Roles ="2")]
[Route("api/admin/orders/{orderId:int}")]
public class AdminFinancialController : ControllerBase
{
    private readonly IFinancialService _service;

    public AdminFinancialController(IFinancialService service)
    {
        _service = service;
    }
    
    private int CurrentUserId()
    {
        var value =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("UserId");

        if (!int.TryParse(value, out int id) || id <= 0)
            throw new UnauthorizedAccessException();

        return id;
    }

    [HttpPost("payments")]
    public async Task<IActionResult> RecordPayment(
        int orderId, [FromBody] RecordPaymentDto dto)
    {
        var request = new RecordPaymentRequest
        {
            PaymentType = dto.PaymentType,
            PaymentMethod = dto.PaymentMethod,
            Amount = dto.Amount,
            TransactionReference = dto.TransactionReference,
            Notes = dto.Notes,
            PaidAt = dto.PaidAt
        };

        int id = await _service.RecordPaymentAsync(
            orderId, CurrentUserId(), request);

        return StatusCode(201, new { paymentId = id });
    }

    [HttpPut("payments/{paymentId:int}/decision")]
    public async Task<IActionResult> DecidePayment(
        int orderId, int paymentId,
        [FromBody] PaymentDecisionDto dto)
    {
        await _service.DecidePaymentAsync(
            orderId, paymentId, CurrentUserId(),
            new PaymentDecisionRequest
            {
                Approved = dto.Approved,
                RejectionReason = dto.RejectionReason
            });

        return NoContent();
    }

    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments(int orderId)
    {
        var result = await _service.GetPaymentsAsync(
            orderId, CurrentUserId(), true);

        return Ok(result);
    }

    [HttpGet("payment-summary")]
    public async Task<IActionResult> GetPaymentSummary(int orderId)
    {
        var result = await _service.GetPaymentSummaryAsync(
            orderId, CurrentUserId(), true);

        return result == null ? NotFound() : Ok(result);
    }

    //[HttpPost("purchases")]
    //public async Task<IActionResult> CreatePurchase(
    //    int orderId, [FromBody] PurchaseRequestDto dto)
    //{
    //    var request = new PurchaseRequest
    //    {
    //        SupplierId = dto.SupplierId,
    //        Notes = dto.Notes,
    //        Items = dto.Items.Select(x => new PurchaseItemRequest
    //        {
    //            OrderItemId = x.OrderItemId,
    //            Quantity = x.Quantity,
    //            UnitCost = x.UnitCost
    //        }).ToList()
    //    };

    //    int id = await _service.CreatePurchaseAsync(orderId, CurrentUserId(), request);

    //    return StatusCode(201, new { purchaseId = id });
    //}

    //[HttpPut("purchases/{purchaseId:int}")]
    //public async Task<IActionResult> UpdatePlannedPurchase(
    //    int orderId, int purchaseId,
    //    [FromBody] PurchaseRequestDto dto)
    //{
    //    var request = new PurchaseRequest
    //    {
    //        SupplierId = dto.SupplierId,
    //        Notes = dto.Notes,
    //        Items = dto.Items.Select(x => new PurchaseItemRequest
    //        {
    //            OrderItemId = x.OrderItemId,
    //            Quantity = x.Quantity,
    //            UnitCost = x.UnitCost
    //        }).ToList()
    //    };

    //    await _service.UpdatePlannedPurchaseAsync(
    //        purchaseId, CurrentUserId(), request);

    //    return NoContent();
    //}

    //[HttpPut("purchases/{purchaseId:int}/complete")]
    //public async Task<IActionResult> CompletePurchase(
    //    int orderId, int purchaseId)
    //{
    //    await _service.CompletePurchaseAsync(
    //        purchaseId, CurrentUserId());

    //    return NoContent();
    //}

    //[HttpGet("purchases")]
    //public async Task<IActionResult> GetPurchases(int orderId)
    //{
    //    var result = await _service.GetPurchasesAsync(
    //        orderId, CurrentUserId());

    //    return Ok(result);
    //}

    [HttpPost("refunds")]
    public async Task<IActionResult> CreateRefund(
        int orderId, [FromBody] RefundRequestDto dto)
    {
        var request = new RefundRequest
        {
            PaymentId = dto.PaymentId,
            Amount = dto.Amount,
            RefundReason = dto.RefundReason,
            Notes = dto.Notes
        };

        int id = await _service.CreateRefundAsync(
            orderId, CurrentUserId(), request);

        return StatusCode(201, new { refundId = id });
    }

    [HttpPut("refunds/{refundId:int}/decision")]
    public async Task<IActionResult> DecideRefund(
        int orderId, int refundId,
        [FromBody] RefundDecisionDto dto)
    {
        await _service.DecideRefundAsync(
            orderId, refundId, CurrentUserId(),
            new RefundDecisionRequest
            {
                Approved = dto.Approved,
                RejectionReason = dto.RejectionReason,
                TransactionReference = dto.TransactionReference,
                Notes = dto.Notes
            });

        return NoContent();
    }

    [HttpGet("refunds")]
    public async Task<IActionResult> GetRefunds(int orderId)
    {
        var result = await _service.GetRefundsAsync(
            orderId, CurrentUserId());

        return Ok(result);
    }
}
