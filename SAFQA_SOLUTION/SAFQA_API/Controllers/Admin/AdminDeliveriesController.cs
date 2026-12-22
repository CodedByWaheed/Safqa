using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Deliveries;
using SAFQA_BL.Interface;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Authorize(Roles = "2,3")]
[Route("api/admin")]
public class AdminDeliveriesController : ControllerBase
{
    private readonly IDeliveryService _service;

    public AdminDeliveriesController(IDeliveryService service)
    {
        _service = service;
    }

    private int? GetCurrentUserId()
    {
        var value =User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(value, out var id) && id > 0
            ? id
            : null;
    }

    private string GetClientIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString()
            ?? "0.0.0.0";
    }

    [HttpGet("deliveries")]
    public async Task<IActionResult> GetDeliveries([FromQuery] byte? deliveryStatus,[FromQuery] DateTime? fromDate,[FromQuery] DateTime? toDate,[FromQuery] string? search,[FromServices] IAuthorizationService authorizationService,[FromQuery] int page = 1,[FromQuery] int pageSize = 20)
    {
        var actorId = GetCurrentUserId();

        if (actorId is null)
            return Unauthorized();

        var authresult = await authorizationService.AuthorizeAsync(User, actorId, "deliveries");

        if (!authresult.Succeeded)
            return Forbid(); // 403

        try
        {
            var items = await _service.GetDeliveriesAsync(
                actorId.Value, deliveryStatus,
                fromDate, toDate, search, page, pageSize);

            return Ok(new
            {
                page,
                pageSize,
                totalCount = items.FirstOrDefault()?.TotalCount ?? 0,
                items
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    [HttpGet("orders/{orderId:int}/delivery")]
    public async Task<IActionResult> GetOrderDelivery(int orderId, [FromServices] IAuthorizationService authorizationService)
    {
        var actorId = GetCurrentUserId();
        if (actorId is null) 
            return Unauthorized();
        var authResult = await authorizationService.AuthorizeAsync(User, actorId, "Deliveries");

        if (!authResult.Succeeded)
            return Forbid(); // 403

        var delivery = await _service.GetDeliveryByOrderAsync(
            orderId, actorId.Value);

        return delivery is null ? NotFound() : Ok(delivery);
    }
    

    [HttpPut("orders/{orderId:int}/delivery/assignment")]
    public async Task<IActionResult> AssignCourier(int orderId,[FromBody] AssignCourierRequestDto request,[FromServices] IAuthorizationService authorizationService)
    {
        var actorId = GetCurrentUserId();
        if (actorId is null) return Unauthorized();

        //var authResult = await authorizationService.AuthorizeAsync(User, actorId, "Deliveries");

        //if (!authResult.Succeeded)
        //    return Forbid(); // 403

        try
        {
            await _service.AssignDeliveryAsync(
                orderId,
                request.CourierName,
                request.CourierPhone,
                actorId.Value,
                GetClientIp());

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
    
    
    [HttpPut("deliveries/{deliveryId:int}/status")]
    public async Task<IActionResult> SetDeliveryStatus(int deliveryId, [FromServices] IAuthorizationService authorizationService, [FromBody] SetDeliveryStatusRequestDto request)
    {
        var actorId = GetCurrentUserId();
        if (actorId is null)
            return Unauthorized();

        var authResult = await authorizationService.AuthorizeAsync(User, actorId, "Deliveries");

        if (!authResult.Succeeded)
            return Forbid(); // 403

        try
        {
            await _service.SetDeliveryStatusAsync(
                deliveryId,
                request.DeliveryStatus,
                request.Notes,
                actorId.Value,
                GetClientIp());

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}