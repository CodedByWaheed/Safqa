using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SAFQA_BL.DTOs.UserDTO
{
    public record UserResponseDto(
     int UserId,
     string FullName,
     string Email,
     string? Phone,
     int RoleId,
     bool IsActive,
     DateTime CreatedAt);
}
