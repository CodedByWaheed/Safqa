
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_BL.Services;
using SAFQA_DL.Interfaces;
using SAFQA_BL.Models;
using System.Security.Claims;

namespace SAFQA_API.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AAuthController : ControllerBase
    {
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IUserRepository _userRepository;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IPasswordHasher<UserModel> _passwordService;

        private const int AccessTokenLifetimeSeconds = 900;

        public AAuthController(
            IRefreshTokenService refreshTokenService,
            IUserRepository userRepository,
            IJwtTokenService jwtTokenService,
            IPasswordHasher<UserModel> passwordService)
        {
            _refreshTokenService = refreshTokenService;
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
            _passwordService = passwordService;

        }
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequest request)
        {
            var user = await _userRepository.GetByEmailAsync(request.Email);

            if (user == null || !user.IsActive)
                return Unauthorized(new { message = "Invalid credentials." });

            var userModel = new UserModel
            {
                UserId = user.UserId,
                FullName = user.FullName,
                Email = user.Email,
                PasswordHash = user.PasswordHash,
                Phone = user.Phone,
                RoleId = user.RoleId,
                PermissionMask = user.PermissionMask,
                IsActive = user.IsActive,
                CreatedAt = user.CreatedAt
            };

            var result = _passwordService.VerifyHashedPassword(userModel,user.PasswordHash, request.Password);

            if (result != PasswordVerificationResult.Success)
                return Unauthorized(new { message = "Invalid credentials." });

            // Resolve current role name and permission mask from DB.
            // Replace these properties with your actual user/role model.
            var accessToken = _jwtTokenService.GenerateToken(user.UserId,user.Email ,user.RoleId.ToString(),user.PermissionMask);

            var refresh = await _refreshTokenService.IssueAsync(user.UserId);

            return Ok(new AuthResponse(
                accessToken,
                refresh.RefreshToken,
                900));
        }

        [HttpPost("refresh-token")]
        [AllowAnonymous]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RefreshToken))
                return Unauthorized();

            var result = await _refreshTokenService.RotateAsync(request.RefreshToken);

            if (result == null)
                return Unauthorized();

            var user = await _userRepository.GetByIdAsync(result.UserId);

            if (user == null || !user.IsActive)
            {
                await _refreshTokenService.RevokeAsync(result.RefreshToken,result.UserId);

                return Unauthorized();
            }

            var accessToken =_jwtTokenService.GenerateToken(user.UserId,user.Email,user.RoleId.ToString(),user.PermissionMask);

            return Ok(new AuthResponse(
                accessToken,
                result.RefreshToken,
                AccessTokenLifetimeSeconds));
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] LogoutRequest request)
        {
            var userIdClaim =
                User.FindFirst(ClaimTypes.NameIdentifier)?.Value
                ?? User.FindFirst("sub")?.Value;

            if (!int.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            await _refreshTokenService.RevokeAsync(
                request.RefreshToken,
                userId);

            return NoContent();
        }
    }
}
