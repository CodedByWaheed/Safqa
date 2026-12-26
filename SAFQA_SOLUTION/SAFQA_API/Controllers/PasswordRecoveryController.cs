using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Auth.PasswordChange;
using SAFQA_BL.DTOs.Auth.PasswordRecovery;
using SAFQA_BL.Interfaces.Auth;
using System.Security.Claims;

namespace SAFQA_API.Controllers;

[ApiController]
[Authorize]
[Route("api/auth/password-recovery")]
public class PasswordRecoveryController : ControllerBase
{
    private readonly IPasswordRecoveryService _recovery;
    public PasswordRecoveryController(IPasswordRecoveryService recovery)
    {
        _recovery = recovery;

    }

    private string ClientIp => HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

    [HttpPost("password-recovery/request-otp")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestRecoveryOtp([FromBody] RecoveryRequestOtpDto request)
    {
        await _recovery.RequestOtpAsync(request.Email, request.Channel, ClientIp);
        return Accepted(new { message = "If the account and channel are eligible, a code will be sent." });
    }

    [HttpPost("password-recovery/confirm")]
    [AllowAnonymous]
    public async Task<IActionResult> ConfirmRecovery([FromBody] RecoveryConfirmDto request, CancellationToken ct)
    {
        var status = await _recovery.ConfirmAsync(request.Email, request.Otp, request.NewPassword, ClientIp, ct);

        return status switch
        {
            RecoveryStatus.Success => Ok(new { message = "Password changed. Please sign in." }),
            RecoveryStatus.WeakPassword => BadRequest(new { message = "Password is too short or too common." }),
            RecoveryStatus.SamePassword => BadRequest(new { message = "New password must be different." }),
            _ => BadRequest(new { message = "Unable to verify the code or change the password." })
        };
    }
}
