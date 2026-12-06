using SAFQA_DL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Interfaces
{
    public interface IUserRepository
    {
        Task<UserModel?> GetByIdAsync(int userId);
        Task<UserModel?> GetByEmailAsync(string email);
        Task<List<UserModel>> GetAllAsync();
        Task<bool> EmailExistsAsync(string email);

        Task<int> CreateAsync(UserModel user);
        Task<bool> UpdateAsync(UserModel user);
        Task<bool> UpdateStatusAsync(int userId, bool isActive);
    }
}
