using Microsoft.AspNetCore.Identity;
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

        public async Task<AuthResponse?> LoginAsync(LoginRequest dto)
        {
            var user = await _userRepository.GetByEmailAsync(dto.Email);

            if (user == null || !user.IsActive)
                return null;

            var verificationResult =
                _passwordHasher.VerifyHashedPassword(
                    user,
                    user.PasswordHash,
                    dto.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
                return null;

            // RoleName and PermissionMask must be populated
            // by your user query or role lookup.
            var accessToken = _jwtTokenService.GenerateToken(
                user.UserId,
                user.Email,
                user.RoleId.ToString()  ,
                user.PermissionMask);

            var refreshToken =
                await _refreshTokenService.IssueAsync(user.UserId);

            return new AuthResponse(
                accessToken,
                refreshToken.RefreshToken,
                900);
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

            var accessToken = _jwtTokenService.GenerateToken(
                user.UserId,
                user.Email,
                user.RoleId.ToString(),
                user.PermissionMask);

            return new AuthResponse(
                accessToken,
                rotatedToken.RefreshToken,
                900);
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