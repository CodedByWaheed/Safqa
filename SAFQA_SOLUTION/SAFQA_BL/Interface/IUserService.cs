using SAFQA_BL.DTOs.UserDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Interface
{
    public interface IUserService
    {
        Task<UserResponseDto?> GetByIdAsync(int id);
        Task<List<UserResponseDto>> GetAllAsync();

        Task<int> RegisterCustomerAsync(RegisterUserDto dto);
        Task<int> CreateAdminUserAsync(AdminCreateUserDto dto);

        Task<int> CreateCustomerByAdminAsync(AdminCreateCustomerDto dto);
        Task<bool> UpdateAdminUserAsync(int id, UpdateUserDto dto);
        Task<bool> UpdateOwnProfileAsync(int userId, UpdateProfileDto dto);

        Task<bool> ChangeStatusAsync(int targetUserId,int actingAdminId,bool isActive);
    }
}
