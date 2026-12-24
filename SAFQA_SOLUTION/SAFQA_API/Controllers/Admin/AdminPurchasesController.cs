using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Finance;
using SAFQA_DL.Models.Finance;
using SAFQA_BL.Interface;
using System.Security.Claims;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Authorize(Roles = "2")]
[Route("api/admin/orders/{orderId:int}/purchases")]
public class AdminPurchasesController : ControllerBase
{
    private readonly IFinancialService _service;

    public AdminPurchasesController(IFinancialService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? User.FindFirstValue("UserId");

        if (!int.TryParse(value, out int id) || id <= 0)
            throw new UnauthorizedAccessException();

        return id;
    }

    /// <summary>
    /// Creates the initial purchase attempts from the customer's accepted bidding quote.
    /// Existing attempts are not duplicated.
    /// </summary>
    [Obsolete("Deprecated: use the Supplier Bidding quote workflow.This endpoint remains available for legacy/manual orders.")]

    [HttpPost]
    public async Task<IActionResult> CreatePurchasePlan(int orderId)
    {
        int createdCount = await _service.CreatePurchasePlanAsync(
            orderId,
            CurrentUserId());

        return Ok(new
        {
            orderId,
            createdAttempts = createdCount,
            message = createdCount == 0
                ? "Purchase plan already exists or there are no missing items."
                : "Purchase attempts created from the accepted bidding quote."
        });
    }

    /// <summary>
    /// Returns every supplier attempt, including rejected attempts and quality notes.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetPurchases(int orderId)
    {
        var result = await _service.GetPurchasesAsync(
            orderId,
            CurrentUserId());

        return Ok(result);
    }

    /// <summary>
    /// Records the quality result for one supplier attempt.
    /// If rejected, the system automatically assigns the next supplier
    /// offering the same price.
    /// </summary>
    [HttpPut("{purchaseId:int}")]
    public async Task<IActionResult> RecordQualityDecision(
        int orderId,
        int purchaseId,
        [FromBody] PurchaseQualityDecisionDto dto)
    {
        var request =
            new PurchaseQualityDecisionRequest
            {
                QualityAccepted = dto.QualityAccepted,
                Notes = dto.Notes
            };

        var result = await _service.RecordPurchaseQualityDecisionAsync(
            orderId,
            purchaseId,
            CurrentUserId(),
            request);

        return Ok(result);
    }

    /// <summary>
    /// Moves the order to ReadyForDelivery only when every confirmed item
    /// passed quality inspection.
    /// </summary>
    [HttpPut("{purchaseId:int}/complete")]
    public async Task<IActionResult> CompletePurchaseWorkflow(
        int orderId,
        int purchaseId)
    {
        await _service.CompletePurchaseAsync(
            orderId,
            purchaseId,
            CurrentUserId());

        return Ok(new
        {
            orderId,
            orderStatus = 7,
            message = "All items passed quality inspection. The order is ready for delivery."
        });
    }
}