
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.UserDTO;
using SAFQA_BL.Interface;

namespace JOMLA_API.Controllers;

[Authorize]
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;

    public UsersController(IUserService userService)
    {
        _userService = userService;
    }

    // Public registration: role is assigned server-side.
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserDto dto)
    {
        var userId = await _userService.RegisterCustomerAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = userId },
            new { userId });
    }

    // Admin only: protect with actual permission policy.
    //[Authorize(Policy = "ManageUsers")]
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        return Ok(await _userService.GetAllAsync());
    }

    //[Authorize(Policy = "ManageUsers")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetByIdAsync(id);

        return user is null ? NotFound() : Ok(user);
    }

    ////[Authorize(Policy = "ManageUsers")]
    //[HttpPost]
    //public async Task<IActionResult> AdminCreate(AdminCreateUserDto dto)
    //{
    //    var id = await _userService.CreateAdminUserAsync(dto);
    //    return CreatedAtAction(nameof(GetById), new { id }, new { id });
    //}

    //[Authorize(Policy = "ManageUsers")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> AdminUpdate(
        int id,
        UpdateUserDto dto)
    {
        var updated = await _userService.UpdateAdminUserAsync(id, dto);

        return updated ? NoContent() : NotFound();
    }

    // Profile: userId comes from authenticated claims, never from body.
    //[Authorize]
    [HttpPut("me")]
    public async Task<IActionResult> UpdateMyProfile(UpdateProfileDto dto)
    {
        var claim = User.FindFirst("UserId")?.Value
                    ?? User.FindFirst(
                        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(claim, out var userId))
            return Unauthorized();

        var updated =
            await _userService.UpdateOwnProfileAsync(userId, dto);

        return updated ? NoContent() : NotFound();
    }

    //[Authorize(Policy = "ManageUsers")]
    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(
        int id,
        UpdateUserStatusDto dto)
    {
        var claim = User.FindFirst("UserId")?.Value
                    ?? User.FindFirst(
                        System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

        if (!int.TryParse(claim, out var adminId))
            return Unauthorized();

        var updated = await _userService.ChangeStatusAsync(
            id, adminId, dto.IsActive);

        return updated ? NoContent() : NotFound();
    }
}