using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Bidding;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/bidding")]
[Authorize]
public sealed class AdminBiddingController : ControllerBase
{
    private readonly IBiddingService _service;

    public AdminBiddingController(IBiddingService service)
    {
        _service = service;
    }

    private int CurrentUserId()
    {
        var value =User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value?? User.FindFirst("sub")?.Value;

        if (!int.TryParse(value, out var id))
            throw new UnauthorizedAccessException(
                "Invalid user identifier."
            );

        return id;
    }

    // ADMIN: Create draft round

    [Authorize(Roles = "2")]
    [HttpPost("admin/orders/{orderId:int}/rounds")]
    public async Task<IActionResult> CreateRound(int orderId)
    {
        var result = await _service.CreateRoundAsync(
            orderId,
            CurrentUserId()
        );

        return Ok(result);
    }

    // ADMIN: Activate round

    [Authorize(Roles = "2")]
    [HttpPost("admin/rounds/{roundId:int}/activate")]
    public async Task<IActionResult> ActivateRound(int roundId)
    {
        await _service.ActivateRoundAsync(
            roundId,
            CurrentUserId()
        );

        return NoContent();
    }

    // ADMIN: View round results

    [Authorize(Roles = "2")]
    [HttpGet("admin/rounds/{roundId:int}/results")]
    public async Task<IActionResult> GetResults(int roundId)
    {
        return Ok(
            await _service.GetAdminResultsAsync(roundId)
        );
    }

    // ADMIN: Close round

    [Authorize(Roles = "2")]
    [HttpPost("admin/rounds/{roundId:int}/close")]
    public async Task<IActionResult> CloseRound(int roundId,[FromBody] CloseBiddingRoundRequest request)
    {
        return Ok(
            await _service.CloseRoundAsync(
                roundId,
                CurrentUserId(),
                request.CloseEarly
            )
        );
    }

    // ADMIN: Exclude invalid bid

    [Authorize(Roles = "2")]
    [HttpPost("admin/rounds/{roundId:int}/exclude-bid")]
    public async Task<IActionResult> ExcludeBid(int roundId,[FromBody] ExcludeBidItemRequest request)
    {
        await _service.ExcludeBidItemAsync(
            roundId,
            request.BidItemId,
            CurrentUserId(),
            request.Reason
        );

        return NoContent();
    }

    // ADMIN: Cancel round

    [Authorize(Roles = "2")]
    [HttpPost("admin/rounds/{roundId:int}/cancel")]
    public async Task<IActionResult> CancelRound(int roundId,[FromBody] CancelBiddingRoundRequest request)
    {
        await _service.CancelRoundAsync(
            roundId,
            CurrentUserId(),
            request.Reason
        );

        return NoContent();
    }

    // ADMIN: Create customer quote

    [Authorize(Roles = "2")]
    [HttpPost("admin/rounds/{roundId:int}/quote")]
    public async Task<IActionResult> CreateQuote(int roundId,[FromBody] CreateCustomerQuoteRequest request)
    {
        return Ok(
            await _service.CreateQuoteAsync(
                roundId,
                CurrentUserId(),
                request
            )
        );
    }

    // ADMIN: Send quote

    [Authorize(Roles = "2")]
    [HttpPost("admin/quotes/{quoteId:long}/send")]
    public async Task<IActionResult> SendQuote(long quoteId)
    {
        await _service.SendQuoteAsync(quoteId,CurrentUserId());

        return NoContent();
    }

    // ADMIN: Record customer decision

    [Authorize(Roles = "2")]
    [HttpPost("admin/quotes/{quoteId:long}/decision")]
    public async Task<IActionResult> RecordDecision(long quoteId,[FromBody] RecordQuoteDecisionRequest request)
    {
        await _service.RecordQuoteDecisionAsync(
            quoteId,
            CurrentUserId(),
            request
        );

        return NoContent();
    }

   


   

}