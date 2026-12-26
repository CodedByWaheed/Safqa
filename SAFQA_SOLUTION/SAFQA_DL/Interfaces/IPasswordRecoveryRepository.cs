using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Interfaces
{
    public interface IPasswordRecoveryRepository
    {
        Task EnqueueAsync(byte[] accountKey, string email, string channel, string ip);
        Task<bool> VerifyOtpAsync(int? userId, byte[] accountKey, byte[] otpHash, string ip);
        Task<bool> ResetAsync(int userId, byte[] otpHash, string newPasswordHash, string ip);
    }
}
