
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;
using System.Security.Claims;

namespace SAFQA_API.Controllers;

[ApiController]
//[Authorize]
[Route("api/orders/{orderId:int}")]
public class CustomerFinancialController : ControllerBase
{
    private readonly IFinancialService _service;

    public CustomerFinancialController(IFinancialService service)
    {
        _service = service;
    }

    private int? CurrentUserId()
    {
        var value =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(value, out int id) && id > 0
            ? id
            : null;
    }

    [HttpGet("payments")]
    public async Task<IActionResult> GetPayments(int orderId)
    {
        var userId = CurrentUserId();

        if (userId == null)
            return Unauthorized();

        var result = await _service.GetPaymentsAsync(
            orderId, userId.Value, false);

        return Ok(result.Select(p => new
        {
            p.PaymentId,
            p.OrderId,
            p.PaymentType,
            p.PaymentMethod,
            p.Amount,
            p.PaymentStatus,
            p.TransactionReference,
            p.PaidAt,
            p.VerifiedAt,
            p.CreatedAt
        }));
    }

    [HttpGet("payment-summary")]
    public async Task<IActionResult> GetPaymentSummary(int orderId)
    {
        var userId = CurrentUserId();

        if (userId == null)
            return Unauthorized();

        var result = await _service.GetPaymentSummaryAsync(
            orderId, userId.Value, false);

        return result == null ? NotFound() : Ok(result);
    }
}
