using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.DTOs.Auth;
using SAFQA_BL.DTOs.Auth.PasswordRecovery;
using SAFQA_BL.Interface;
using SAFQA_BL.Interfaces.Auth;
using System.Security.Claims;

namespace SAFQA_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AAuthController : ControllerBase
    {
        private readonly IAuthService _authService;
       

        public AAuthController(IAuthService authService)
        {
            _authService = authService;
        }

        // Login using Email
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(
            [FromBody] LoginRequest request)
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid credentials."
                });
            }

            return Ok(result);
        }

        // Login using Phone
        [HttpPost("login/phone")]
        [AllowAnonymous]
        public async Task<IActionResult> LoginByPhone(
            [FromBody] PhoneLoginRequest request)
        {
            var result = await _authService.LoginByPhoneAsync(request);

            if (result == null)
            {
                return Unauthorized(new
                {
                    message = "Invalid credentials."
                });
            }

            return Ok(result);
        }

        // Refresh Token
        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken(
            [FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return Unauthorized();

            var result = await _authService.RefreshTokenAsync(
                request.RefreshToken);

            if (result == null)
                return Unauthorized();

            return Ok(result);
        }

        // Logout
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            await _authService.LogoutAsync(
                request.RefreshToken,
                userId);

            return NoContent();
        }

       
    }
}