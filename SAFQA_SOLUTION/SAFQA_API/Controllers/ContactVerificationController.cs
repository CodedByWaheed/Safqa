using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_API.DTOs.Auth;
using SAFQA_BL.Interface.Auth;
using SAFQA_DL.Interfaces;
using System.Security.Claims;

namespace SAFQA_API.Controllers
{
    [ApiController]
    [Authorize]
    [Route("api/auth/verification")]
    public class ContactVerificationController(IContactVerificationService service) : ControllerBase
    {
        private int UserId => int.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")!);
        private string Ip => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

        [HttpPost("request-otp")]
        public async Task<IActionResult> RequestOtp(VerificationRequestDto dto, CancellationToken ct) =>
            await service.RequestAsync(UserId, dto.Channel, Ip, ct) switch
            {
                "Sent" => Ok(new { message = "Code sent." }),
                "AlreadyVerified" => Conflict(new { message = "Already verified." }),
                "Throttled" => StatusCode(429, new { message = "Please wait before requesting again." }),
                _ => BadRequest(new { message = "This channel is not available." })
            };

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm(VerificationConfirmDto dto) =>
            await service.ConfirmAsync(UserId, dto.Channel, dto.Otp, Ip)
                ? Ok(new { message = "Verified." })
                : BadRequest(new { message = "Invalid or expired code." });
    }
}

