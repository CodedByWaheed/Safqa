using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.DeliveryAddresses;
using SAFQA_BL.Interface;
using SAFQA_BL.Models;

namespace SAFQA_API.Controllers;

[ApiController]
[Route("api")]
[Authorize]
//[Authorize(Policy = "Customer")]
public class DeliveryAddressesController : ControllerBase
{
    private readonly IDeliveryAddressService _service;

    public DeliveryAddressesController(
        IDeliveryAddressService service)
    {
        _service = service;
    }

    private int? GetCurrentUserId()
    {
        var userIdValue =
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub");

        return int.TryParse(userIdValue, out var userId) && userId > 0
            ? userId
            : null;
    }

    [HttpGet("customers/me/delivery-address")]
    [ProducesResponseType(typeof(DeliveryAddressResponseDto),StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMyDeliveryAddress()
    {
        var currentUserId = GetCurrentUserId();

        if (currentUserId is null)
            return Unauthorized();

        var address = await _service.GetMyAddressAsync(
            currentUserId.Value);

        if (address is null)
            return NotFound();

        var response = MapToResponse(address);

        return Ok(response);
    }

    [HttpPut("delivery-address")]
    [ProducesResponseType(typeof(DeliveryAddressResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(DeliveryAddressResponseDto),StatusCodes.Status201Created)]
    public async Task<IActionResult> SaveDeliveryAddress([FromQuery] int userId,[FromBody] DeliveryAddressRequestDto request , [FromServices] IAuthorizationService authorizationService)
    {
        var currentUserId = GetCurrentUserId();


        if (currentUserId is null)
            return Unauthorized();

        /*
          The contract requires query userId to match the JWT identity.
          Never trust the query parameter as the actual identity.
        */
        //if (userId != currentUserId.Value)
        //    return Forbid();
        var authresult = await authorizationService.AuthorizeAsync(User, userId, "deliveries");

        if (!authresult.Succeeded)
            return Forbid(); // 403

        try
        {
            var (address, wasCreated) = await _service.SaveAddressAsync(currentUserId.Value,
                    new DeliveryAddressRequestModel
                    {
                        City = request.City,
                        Area = request.Area,
                        DetailedAddress = request.DetailedAddress,
                        AddressNotes = request.AddressNotes
                    });

            var response = MapToResponse(address);

            if (wasCreated)
                return CreatedAtAction(
                    nameof(GetMyDeliveryAddress),
                    response);

            return Ok(response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    private static DeliveryAddressResponseDto MapToResponse(
        SAFQA_DL.Models.DeliveryAddressModel address)
    {
        return new DeliveryAddressResponseDto
        {
            AddressId = address.AddressId,
            UserId = address.UserId,
            City = address.City,
            Area = address.Area,
            DetailedAddress = address.DetailedAddress,
            AddressNotes = address.AddressNotes
        };
    }
}