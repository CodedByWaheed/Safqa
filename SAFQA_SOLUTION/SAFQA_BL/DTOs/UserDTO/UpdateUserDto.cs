using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.DTOs.UserDTO
{
    public record UpdateUserDto(
    string FullName,
    string Email,
    string? Phone,
    int RoleId);
}
