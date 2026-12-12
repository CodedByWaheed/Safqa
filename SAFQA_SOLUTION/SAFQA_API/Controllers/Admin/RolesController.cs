using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

using SAFQA_BL.Interface;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/admin/roles")]
[Authorize(Policy = "ManageRoles")]
public class RolesController : ControllerBase
{
    private readonly IRoleService _roleService;

    public RolesController(IRoleService roleService)
    {
        _roleService = roleService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var roles = await _roleService.GetAllAsync();

        var response = roles.Select(r => new RoleResponseDto(
            r.RoleId,
            r.RoleName,
            r.IsStaff,
            r.PermissionMask,
            r.Description));

        return Ok(response);
    }

    [HttpGet("{roleId:int}")]
    public async Task<IActionResult> GetById(int roleId)
    {
        var role = await _roleService.GetByIdAsync(roleId);

        if (role is null)
            return NotFound();

        var response = new RoleDetailsResponseDto(
            role.RoleId,
            role.RoleName,
            role.IsStaff,
            role.PermissionMask,
            role.Description,
            role.Permissions.Select(p => new PermissionResponseDto(
                p.PermissionId,
                p.PermissionName,
                p.BitValue,
                p.Description)).ToList());

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        [FromBody] CreateRoleRequestDto request)
    {
        try
        {
            var roleId = await _roleService.CreateAsync(
                request.RoleName,
                request.Description);

            return CreatedAtAction(
                nameof(GetById),
                new { roleId },
                new { roleId });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{roleId:int}")]
    public async Task<IActionResult> Update(
        int roleId,
        [FromBody] UpdateRoleRequestDto request)
    {
        try
        {
            await _roleService.UpdateAsync(
                roleId,
                request.RoleName,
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

    [HttpPut("{roleId:int}/permissions")]
    public async Task<IActionResult> AssignPermissions(
        int roleId,
        [FromBody] AssignRolePermissionsRequestDto request)
    {
        try
        {
            await _roleService.AssignPermissionsAsync(
                roleId,
                request.PermissionIds);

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