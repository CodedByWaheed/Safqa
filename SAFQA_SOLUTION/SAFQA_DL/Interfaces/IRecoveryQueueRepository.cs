using SAFQA_DL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_DL.Interfaces
{
    public interface IRecoveryQueueRepository
    {
        Task<RecoveryMessage?> ClaimAsync();
        Task<bool> IssueOtpAsync(long queueId, int userId, byte[] accountKey, string channel, byte[] otpHash);
        Task MarkProcessedAsync(long queueId);
    }
}
