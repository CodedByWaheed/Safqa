using Microsoft.AspNetCore.Identity;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using SAFQA_BL.DTOs.UserDTO;
using SAFQA_BL.Exceptions;
using SAFQA_BL.Interface;
using SAFQA_DL.Interfaces;
using SAFQA_DL.Models;


namespace SAFQA_BL.Service
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repository;
        private readonly IPasswordHasher<UserDataModel> _passwordHasher;
        private readonly int _customerRoleId;

        public UserService(
            IUserRepository repository,
            IPasswordHasher<UserDataModel> passwordHasher,
            IConfiguration configuration)
        {
            _repository = repository;
            _passwordHasher = passwordHasher;

            _customerRoleId = configuration.GetValue<int>("Roles:CustomerRoleId");

            if (_customerRoleId <= 0)
                throw new InvalidOperationException("CustomerRoleId configuration is invalid.");
        }

        private static UserResponseDto ToResponse(UserDataModel user) =>
            new(
                user.UserId,
                user.FullName,
                user.Email,
                user.Phone,
                user.RoleId,
                user.IsActive,
                user.CreatedAt);

        public async Task<UserResponseDto?> GetByIdAsync(int id)
        {
            var user = await _repository.GetByIdAsync(id);
            return user is null ? null : ToResponse(user);
        }


        public async Task<int> CreateCustomerByAdminAsync(AdminCreateCustomerDto dto)
        {
            ValidateUserFields(dto.FullName,dto.Email,dto.Phone);

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
            {
                throw new ValidationException("Password must be at least 8 characters.");
            }

            var email = NormalizeEmail(dto.Email);

            if (await _repository.EmailExistsAsync(email))
                throw new DuplicateResourceException("User", "email");

            var user = new UserDataModel
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = NormalizePhone(dto.Phone),

                // Always Customer
                RoleId = _customerRoleId,
                IsActive = true
            };

            user.PasswordHash =
                _passwordHasher.HashPassword(user, dto.Password);

            try
            {
                return await _repository.CreateAsync(user);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        public async Task<List<UserResponseDto>> GetAllAsync()
        {
            var users = await _repository.GetAllAsync();
            return users.Select(ToResponse).ToList();
        }

        public async Task<int> RegisterCustomerAsync(RegisterUserDto dto)
        {
            ValidateUserFields(dto.FullName, dto.Email, dto.Phone);

            if (string.IsNullOrWhiteSpace(dto.Password) ||dto.Password.Length < 8)
                throw new ValidationException("Password must be at least 8 characters.");

            var email = NormalizeEmail(dto.Email);

            if (await _repository.EmailExistsAsync(email))
                throw new DuplicateResourceException("User", "email");

            if (string.IsNullOrWhiteSpace(email) ||email.Trim().Length > 254 ||!email.Contains('@'))
            {
                throw new ValidationException("Invalid email format.");
            }

            var user = new UserDataModel
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = NormalizePhone(dto.Phone),

                // Public registration can ONLY create a Customer.
                RoleId = _customerRoleId,
                IsActive = true
            };

            user.PasswordHash =_passwordHasher.HashPassword(user, dto.Password);

            try 
            { 
                return await _repository.CreateAsync(user);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        public async Task<int> CreateAdminUserAsync(AdminCreateUserDto dto)
        {
            ValidateUserFields(dto.FullName, dto.Email, dto.Phone);

            if (string.IsNullOrWhiteSpace(dto.Password) ||dto.Password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters.");

            if (dto.RoleId <= 0)
                throw new ArgumentException("Invalid RoleId.");

            var email = NormalizeEmail(dto.Email);

            if (await _repository.EmailExistsAsync(email))
                throw new InvalidOperationException("Email already exists.");

            // TODO: Validate RoleId exists in Roles table.
            // Prefer a RolesRepository method instead of trusting the request.

            var user = new UserDataModel
            {
                FullName = dto.FullName.Trim(),
                Email = email,
                Phone = NormalizePhone(dto.Phone),
                RoleId = dto.RoleId,
                IsActive = true
            };

            user.PasswordHash =_passwordHasher.HashPassword(user, dto.Password);
            try {
            return await _repository.CreateAsync(user);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        public async Task<bool> UpdateAdminUserAsync(int id,UpdateUserDto dto)
        {
            ValidateUserFields(dto.FullName, dto.Email, dto.Phone);

            if (dto.RoleId <= 0)
                throw new ArgumentException("Invalid RoleId.");

            var existing = await _repository.GetByIdAsync(id);

            if (existing is null)
                return false;

            var email = NormalizeEmail(dto.Email);

            var emailOwner = await _repository.GetByEmailAsync(email);

            if (emailOwner is not null && emailOwner.UserId != id)
                throw new InvalidOperationException("Email already exists.");

            existing.FullName = dto.FullName.Trim();
            existing.Email = email;
            existing.Phone = NormalizePhone(dto.Phone);
            existing.RoleId = dto.RoleId;

            // Never accept PasswordHash from the request.
            try
            {
                return await _repository.UpdateAsync(existing);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        public async Task<bool> UpdateOwnProfileAsync(int userId,UpdateProfileDto dto)
        {
            ValidateUserFields(dto.FullName, dto.Email, dto.Phone);

            var user = await _repository.GetByIdAsync(userId);

            if (user is null)
                return false;

            var email = NormalizeEmail(dto.Email);
            var emailOwner = await _repository.GetByEmailAsync(email);

            if (emailOwner is not null && emailOwner.UserId != userId)
                throw new InvalidOperationException("Email already exists.");

            user.FullName = dto.FullName.Trim();
            user.Email = email;
            user.Phone = NormalizePhone(dto.Phone);

            // RoleId and IsActive intentionally untouched.
            try
            {

                return await _repository.UpdateAsync(user);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        

        public async Task<bool> ChangeStatusAsync(int targetUserId,int actingAdminId,bool isActive)
        {
            if (targetUserId == actingAdminId && !isActive)
                throw new InvalidOperationException(
                    "Admin cannot deactivate their own account.");

            var target = await _repository.GetByIdAsync(targetUserId);

            if (target is null)
                return false;

            // The rule about preventing deactivation of the last active Admin
            // requires querying role membership/permissions from Roles.
            // Implement it via RolesRepository before enabling this operation.
            try
            {

                return await _repository.UpdateStatusAsync(targetUserId, isActive);
            }
            catch (SqlException ex)
            {
                var mappedException = SqlExceptionMapper.Map(ex);

                if (mappedException is not null)
                    throw mappedException;

                throw;
            }
        }

        private static string NormalizeEmail(string email) => email.Trim().ToLowerInvariant();

        private static string? NormalizePhone(string? phone) => string.IsNullOrWhiteSpace(phone) ? null : phone.Trim();

        private static void ValidateUserFields(string fullName,string email,string? phone)
        {
            if (string.IsNullOrWhiteSpace(fullName) ||fullName.Trim().Length > 150)
                throw new ValidationException("Invalid FullName. can not be empty or exceed 150 characters.");

            if (string.IsNullOrWhiteSpace(email) ||email.Trim().Length > 254 ||!email.Contains('@'))
                throw new ValidationException("Invalid Email. can not be empty, exceed 254 characters, or be invalid.");

            if (phone?.Length > 20)
                throw new ValidationException("Phone is too long. can not exceed 20 characters.");
        }
    }
}
