using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.Interface.Auth
{
    public interface ISmsSender
    {
        Task SendAsync(string phone,string message,CancellationToken cancellationToken = default);
    }
}
