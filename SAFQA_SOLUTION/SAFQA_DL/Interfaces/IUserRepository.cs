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
        Task<UserDataModel?> GetByIdAsync(int userId);
        Task<UserDataModel?> GetByEmailAsync(string email);
        Task<UserDataModel?> GetByPhoneAsync(string phone);

        Task<List<UserDataModel>> GetAllAsync();
        Task<bool> EmailExistsAsync(string email);

        Task<int> CreateAsync(UserDataModel user);
        Task<bool> UpdateAsync(UserDataModel user);
        Task<bool> UpdateStatusAsync(int userId, bool isActive);

        Task<string?> GetSecurityStampAsync(int userId);

    }
}
