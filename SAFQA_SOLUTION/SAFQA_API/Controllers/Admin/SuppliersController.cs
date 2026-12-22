using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using SAFQA_API.DTOs.Suppliers;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/admin/suppliers")]
[Authorize(Roles = "2,3")]
//[Authorize(Policy = "Admin")]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _supplierService;

    public SuppliersController(ISupplierService supplierService)
    {
        _supplierService = supplierService;
    }

    // GET: api/v1/admin/suppliers
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] string? search,[FromQuery] bool? isActive,[FromQuery] int page = 1,[FromQuery] int pageSize = 10)
    {
        try
        {
            SetCurrentAdminContext();

            var result = await _supplierService.GetAllAsync(
                search, isActive, page, pageSize);

            return Ok(new
            {
                items = result.Items,
                pagination = new
                {
                    result.TotalCount,
                    result.Page,
                    result.PageSize,
                    result.TotalPages
                }
            });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number == 51001)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // GET: api/v1/admin/suppliers/{supplierId}
    [HttpGet("{supplierId:int}")]
    public async Task<IActionResult> GetById(int supplierId)
    {
        try
        {
            SetCurrentAdminContext();

            var supplier = await _supplierService.GetByIdAsync(supplierId);

            if (supplier == null)
                return NotFound(new { message = "Supplier not found." });

            return Ok(supplier);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/v1/admin/suppliers
    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] SupplierRequestDto dto)
    {
        try
        {
            SetCurrentAdminContext();

            var request = MapToRequestModel(dto);

            var supplierId = await _supplierService.CreateAsync(request);

            return StatusCode(201, new { supplierId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number is >= 51002 and <= 51006)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/v1/admin/suppliers/{supplierId}
    [HttpPut("{supplierId:int}")]
    public async Task<IActionResult> Update(
        int supplierId,
        [FromBody] SupplierRequestDto dto)
    {
        try
        {
            SetCurrentAdminContext();

            var request = MapToRequestModel(dto);

            await _supplierService.UpdateAsync(supplierId, request);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number == 51007)
        {
            return NotFound(new { message = "Supplier not found." });
        }
        catch (SqlException ex) when (ex.Number is >= 51002 and <= 51006)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // PUT: api/v1/admin/suppliers/{supplierId}/status
    [HttpPut("{supplierId:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int supplierId,
        [FromBody] SupplierStatusRequestDto dto)
    {
        try
        {
            SetCurrentAdminContext();

            await _supplierService.UpdateStatusAsync(
                supplierId, dto.IsActive);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (SqlException ex) when (ex.Number == 51007)
        {
            return NotFound(new { message = "Supplier not found." });
        }
    }

    private void SetCurrentAdminContext()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        if (!int.TryParse(userIdValue, out var userId))
            throw new UnauthorizedAccessException("Invalid user identity.");

        // Per-request context, available for future audit middleware.
        HttpContext.Items["AdminUserId"] = userId;
    }

    private static SupplierRequestModel MapToRequestModel(
        SupplierRequestDto dto)
    {
        return new SupplierRequestModel
        {
            SupplierName = dto.SupplierName,
            Address = dto.Address,
            Notes = dto.Notes,

            Contacts = dto.Contacts.Select(c =>
                new SupplierContactRequestModel
                {
                    ContactName = c.ContactName,
                    Phone = c.Phone,
                    IsPrimary = c.IsPrimary,
                    Notes = c.Notes
                }).ToList()
        };
    }
}