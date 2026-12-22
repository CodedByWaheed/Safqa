using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Authorize(Roles = "2 , 3")]
[Route("api/admin/reports")]
public class AdminReportsController : ControllerBase
{
    private readonly IReportsService _service;

    public AdminReportsController(IReportsService service)
    {
        _service = service;
    }

    private int? GetCurrentUserId()
    {
        var value =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(value, out var id) && id > 0
            ? id
            : null;
    }

    private IActionResult ValidatePeriod(DateTime? fromDate, DateTime? toDate)
    {
        if (fromDate.HasValue && toDate.HasValue &&
            fromDate.Value.Date > toDate.Value.Date)
        {
            return BadRequest(new
            {
                message = "FromDate cannot be after ToDate."
            });
        }

        return null!;
    }

    [HttpGet("orders/total")]
    public async Task<IActionResult> GetOrdersTotal(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetOrdersTotalAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("orders/by-status")]
    public async Task<IActionResult> GetOrdersByStatus(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetOrdersByStatusAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("orders/value")]
    public async Task<IActionResult> GetOrdersValue(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetOrdersValueAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("purchases/total")]
    public async Task<IActionResult> GetPurchasesTotal(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetPurchasesTotalAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("initial-product-margin")]
    public async Task<IActionResult> GetInitialProductMargin(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetInitialProductMarginAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("products/top")]
    public async Task<IActionResult> GetTopProducts(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetTopProductsAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("purchases/by-supplier")]
    public async Task<IActionResult> GetPurchasesBySupplier(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetPurchasesBySupplierAsync(id.Value, fromDate, toDate));
    }

    [HttpGet("revenue-breakdown")]
    public async Task<IActionResult> GetRevenueBreakdown(
        [FromQuery] DateTime? fromDate,
        [FromQuery] DateTime? toDate)
    {
        var id = GetCurrentUserId();
        if (id is null) return Unauthorized();

        var validation = ValidatePeriod(fromDate, toDate);
        if (validation is not null) return validation;

        return Ok(await _service.GetRevenueBreakdownAsync(id.Value, fromDate, toDate));
    }
}