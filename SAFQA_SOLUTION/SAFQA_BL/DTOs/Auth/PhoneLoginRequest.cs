using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.DTOs.Auth
{
    public record PhoneLoginRequest(string Phone,string Password);
}
