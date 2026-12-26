using Microsoft.AspNetCore.Identity;
using SAFQA_BL.DTOs.Auth;
using SAFQA_BL.Interface;
using SAFQA_BL.Interfaces.Auth;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;

namespace SAFQA_BL.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenService _refreshTokenService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IPasswordHasher<UserDataModel> _passwordHasher;

        private const int AccessTokenLifetimeSeconds = 900;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenService refreshTokenService,
            IJwtTokenService jwtTokenService,
            IPasswordHasher<UserDataModel> passwordHasher)
        {
            _userRepository = userRepository;
            _refreshTokenService = refreshTokenService;
            _jwtTokenService = jwtTokenService;
            _passwordHasher = passwordHasher;
        }

        // Login using Email
        public async Task<AuthResponse?> LoginAsync(LoginRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Email) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return null;
            }

            var user = await _userRepository.GetByEmailAsync(
                dto.Email.Trim().ToLowerInvariant());

            return await AuthenticateAsync(user, dto.Password);
        }

        // Login using Phone
        public async Task<AuthResponse?> LoginByPhoneAsync(
            PhoneLoginRequest dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Phone) ||
                string.IsNullOrWhiteSpace(dto.Password))
            {
                return null;
            }

            var user = await _userRepository.GetByPhoneAsync(
                dto.Phone.Trim());

            return await AuthenticateAsync(user, dto.Password);
        }

        // Shared authentication logic
        private async Task<AuthResponse?> AuthenticateAsync(
            UserDataModel? user,
            string password)
        {
            if (user == null || !user.IsActive)
                return null;

            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    password);

            if (verificationResult == PasswordVerificationResult.Failed)
                return null;

            var securityStamp = await _userRepository.GetSecurityStampAsync(user.UserId);

            if (string.IsNullOrWhiteSpace(securityStamp))
                throw new InvalidOperationException("User security stamp is missing.");

            var accessToken = _jwtTokenService.GenerateToken(
                user.UserId,
                user.Email,
                user.RoleId.ToString(),
                user.PermissionMask,
                securityStamp);

            var refreshToken =  await _refreshTokenService.IssueAsync(user.UserId);

            var fresh = await _userRepository.GetByEmailAsync(user.Email);
            if (fresh is null || fresh.PasswordHash != user.PasswordHash)
            {
                await _refreshTokenService.RevokeAsync(refreshToken.RefreshToken, user.UserId);
                return null;
            }

            return new AuthResponse(accessToken,refreshToken.RefreshToken,AccessTokenLifetimeSeconds);
        }

        public async Task<AuthResponse?> RefreshTokenAsync(
            string refreshToken)
        {
            var rotatedToken =
                await _refreshTokenService.RotateAsync(refreshToken);

            if (rotatedToken == null)
                return null;

            var user =
                await _userRepository.GetByIdAsync(rotatedToken.UserId);

            if (user == null || !user.IsActive)
            {
                await _refreshTokenService.RevokeAsync(
                    rotatedToken.RefreshToken,
                    rotatedToken.UserId);

                return null;
            }
            var securityStamp = await _userRepository.GetSecurityStampAsync(user.UserId);

            if (string.IsNullOrWhiteSpace(securityStamp))
                throw new InvalidOperationException("User security stamp is missing.");

            var accessToken = _jwtTokenService.GenerateToken(
                user.UserId,
                user.Email,
                user.RoleId.ToString(),
                user.PermissionMask,
                securityStamp);

            return new AuthResponse(
                accessToken,
                rotatedToken.RefreshToken,
                AccessTokenLifetimeSeconds);
        }

        public async Task<bool> LogoutAsync(
            string refreshToken,
            int userId)
        {
            return await _refreshTokenService.RevokeAsync(
                refreshToken,
                userId);
        }
    }
}