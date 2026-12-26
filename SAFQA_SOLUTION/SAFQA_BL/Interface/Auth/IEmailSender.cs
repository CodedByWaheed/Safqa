using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Interface.Auth
{

    public interface IEmailSender
    {
        Task SendAsync(string email,string subject,string body,CancellationToken cancellationToken = default);
    }
}
