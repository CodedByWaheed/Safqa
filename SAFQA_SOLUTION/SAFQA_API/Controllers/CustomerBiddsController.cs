using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interface;
using SAFQA_BL.Models.Bidding;

namespace SAFQA_API.Controllers.Admin;

[ApiController]
[Route("api/CustomerBidds")]
[Authorize]
public sealed class CustomerBiddsController : ControllerBase
{
    private readonly IBiddingService _service;

    public CustomerBiddsController(IBiddingService service)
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
    // CUSTOMER: View own quote only

    //[Authorize(Roles = "1")]
    [HttpGet("customer/quotes/{quoteId:long}")]
    public async Task<IActionResult> CustomerQuote(long quoteId)
    {
        var quote = await _service.GetCustomerQuoteAsync(quoteId, CurrentUserId());

        return quote is null ? NotFound() : Ok(quote);
    }
}
