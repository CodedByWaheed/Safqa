using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Auth.PasswordChange;
using SAFQA_BL.Interfaces.Auth;
using System.Security.Claims;

namespace SAFQA_API.Controllers;

[ApiController]
[Authorize]
[Route("api/auth/password-change")]
public class PasswordChangeController : ControllerBase
{
    private readonly IPasswordChangeService _service;

    public PasswordChangeController(IPasswordChangeService service)
    {
        _service = service;
    }

    private int CurrentUserId
    {
        get
        {
            var value =
                User.FindFirst("sub")?.Value ??
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!int.TryParse(value, out var userId))
                throw new UnauthorizedAccessException();

            return userId;
        }
    }

    private string ClientIp =>
        HttpContext.Connection.RemoteIpAddress?.ToString() ?? "0.0.0.0";

    [HttpGet("channels")]
    public async Task<IActionResult> GetChannels()
    {
        var result = await _service.GetChannelsAsync(CurrentUserId);

        if (result == null)
            return NotFound();

        return Ok(new
        {
            Email = result.EmailVerified ? MaskEmail(result.Email) : null,
            Phone = result.PhoneVerified ? MaskPhone(result.Phone) : null,
            result.EmailVerified,
            result.PhoneVerified
        });
    }

    [HttpPost("request-otp")]
    public async Task<IActionResult> RequestOtp(
        [FromBody] PasswordChangeRequestOtpDto request)
    {
        var result = await _service.RequestOtpAsync(
            CurrentUserId,
            request.Channel,
            request.CurrentPassword,
            ClientIp);

        if (result.RetryAfter > 0)
            Response.Headers.RetryAfter = result.RetryAfter.ToString();

        return result.Code switch
        {
            "OtpSent" => Ok(new { message = "If the selected channel is available, a code has been sent." }),
            "Cooldown" or "Locked" or "UserHourlyLimit" or
            "UserDailyLimit" or "IpHourlyLimit" or "IpDailyLimit"
                => StatusCode(429, new { message = "Please try again later." }),
            "DeliveryFailed" => StatusCode(503, new { message = "Delivery service unavailable." }),
            _ => BadRequest(new { message = "Unable to process this request." })
        };
    }

    [HttpPost("confirm")]
    public async Task<IActionResult> Confirm(
        [FromBody] PasswordChangeConfirmDto request)
    {
        var result = await _service.ConfirmAsync(
            CurrentUserId,
            request.Otp,
            request.NewPassword,
            ClientIp);

        return result.Code switch
        {
            "Success" => Ok(new
            {
                message = "Password changed. Please sign in again."
            }),
            "SamePassword" => BadRequest(new
            {
                message = "New password must be different."
            }),
            _ => BadRequest(new
            {
                message = "Unable to verify the code or change the password."
            })
        };
    }

    private static string? MaskEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return null;

        var parts = email.Split('@');

        if (parts.Length != 2 || parts[0].Length == 0)
            return "***";

        var visible = parts[0][0];

        return $"{visible}***@{parts[1]}";
    }

    private static string? MaskPhone(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        var visible = phone.Length <= 3
            ? phone
            : phone[^3..];

        return $"*****{visible}";
    }
}