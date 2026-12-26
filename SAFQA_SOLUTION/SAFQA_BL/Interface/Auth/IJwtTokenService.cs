using System.Security.Claims;

public interface IJwtTokenService
{
    string GenerateToken(int userId,string email,string role,long permissionMask, string securityStamp);
}