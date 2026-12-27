using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Interface.Auth
{
    public interface IContactVerificationService
    {
        Task<string> RequestAsync(int userId, string channel, string ip, CancellationToken ct);
        Task<bool> ConfirmAsync(int userId, string channel, string otp, string ip);
    }
}
