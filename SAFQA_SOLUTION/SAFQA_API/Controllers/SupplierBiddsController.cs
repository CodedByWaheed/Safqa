using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Bidding;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/SupplierBidds")]
[Authorize]
public sealed class SupplierBiddsController : ControllerBase
{
    private readonly IBiddingService _service;

    public SupplierBiddsController(IBiddingService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        var value = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")?.Value;

        if (!int.TryParse(value, out var id))
            throw new UnauthorizedAccessException(
                "Invalid user identifier."
            );

        return id;
    }

    // TRADER: View open rounds

    //[Authorize(Roles = "1")]
    [AllowAnonymous]
    [HttpGet("trader/rounds")]
    public async Task<IActionResult> TraderRounds()
    {
        return Ok(
            await _service.GetOpenRoundsForTraderAsync(
                CurrentUserId()
            )
        );
    }
    // TRADER: View own bids only

    //[Authorize(Roles = "1")]
    [HttpGet("trader/rounds/{roundId:int}/my-bids")]
    public async Task<IActionResult> MyBids(int roundId)
    {
        return Ok(
            await _service.GetMyBidsAsync(
                roundId,
                CurrentUserId()
            )
        );
    }

    // TRADER: Submit or update bid

    //[Authorize(Roles = "1")]
    [HttpPost("trader/bids")]
    public async Task<IActionResult> SaveBid([FromBody] SaveBidItemRequest request)
    {
        var bidItemId = await _service.SaveBidItemAsync(
            CurrentUserId(),
            request
        );

        return Ok(new
        {
            BidItemId = bidItemId
        });
    }

    // TRADER: Withdraw item bid

    //[Authorize(Roles = "1")]
    [HttpPost("trader/bids/withdraw")]
    public async Task<IActionResult> WithdrawBid([FromBody] WithdrawBidItemRequest request)
    {
        await _service.WithdrawBidItemAsync(
            CurrentUserId(),
            request
        );

        return NoContent();
    }

}
