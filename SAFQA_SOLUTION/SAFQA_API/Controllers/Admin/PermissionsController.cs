using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Permissions;
using SAFQA_BL.Interface;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/admin/permissions")]
//[Authorize(Policy = "ManageRoles")]
[Authorize]
public class PermissionsController : ControllerBase
{
    private readonly IPermissionService _permissionService;

    public PermissionsController(IPermissionService permissionService)
    {
        _permissionService = permissionService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var permissions = await _permissionService.GetAllAsync();

        var response = permissions.Select(p =>
            new PermissionResponseDto(
                p.PermissionId,
                p.PermissionName,
                p.BitValue,
                p.Description));

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreatePermissionRequestDto request)
    {
        try
        {
            var permissionId = await _permissionService.CreateAsync(
                request.PermissionName,
                request.Description);

            return StatusCode(
                StatusCodes.Status201Created,
                new { permissionId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{permissionId:int}")]
    public async Task<IActionResult> Update(
        int permissionId,
        [FromBody] UpdatePermissionRequestDto request)
    {
        try
        {
            await _permissionService.UpdateAsync(
                permissionId,
                request.PermissionName,
                request.Description);

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (KeyNotFoundException)
        {
            return NotFound();
        }
    }
}