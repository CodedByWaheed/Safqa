
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Finance;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Finance;
using System.Security.Claims;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Authorize(Roles = "2,3")]
[Route("api/admin/orders/{orderId:int}")]
public class AdminPurchasesController : ControllerBase
{
    private readonly IFinancialService _service;

    public AdminPurchasesController(IFinancialService service)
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

    

    [HttpPost("purchases")]
    public async Task<IActionResult> CreatePurchase(
        int orderId, [FromBody] PurchaseRequestDto dto)
    {
        var request = new PurchaseRequest
        {
            SupplierId = dto.SupplierId,
            Notes = dto.Notes,
            Items = dto.Items.Select(x => new PurchaseItemRequest
            {
                OrderItemId = x.OrderItemId,
                Quantity = x.Quantity,
                UnitCost = x.UnitCost
            }).ToList()
        };

        int id = await _service.CreatePurchaseAsync(orderId, CurrentUserId(), request);

        return StatusCode(201, new { purchaseId = id });
    }

    [HttpPut("purchases/{purchaseId:int}")]
    public async Task<IActionResult> UpdatePlannedPurchase(
        int orderId, int purchaseId,
        [FromBody] PurchaseRequestDto dto)
    {
        var request = new PurchaseRequest
        {
            SupplierId = dto.SupplierId,
            Notes = dto.Notes,
            Items = dto.Items.Select(x => new PurchaseItemRequest
            {
                OrderItemId = x.OrderItemId,
                Quantity = x.Quantity,
                UnitCost = x.UnitCost
            }).ToList()
        };

        await _service.UpdatePlannedPurchaseAsync(
            purchaseId, CurrentUserId(), request);

        return NoContent();
    }

    [HttpPut("purchases/{purchaseId:int}/complete")]
    public async Task<IActionResult> CompletePurchase(
        int orderId, int purchaseId)
    {
        await _service.CompletePurchaseAsync(
            purchaseId, CurrentUserId());

        return NoContent();
    }

    [HttpGet("purchases")]
    public async Task<IActionResult> GetPurchases(int orderId)
    {
        var result = await _service.GetPurchasesAsync(
            orderId, CurrentUserId());

        return Ok(result);
    }

}
