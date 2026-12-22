using Microsoft.AspNetCore.Authorization;

namespace SAFQA_API.Authorization
{
    // This class represents the authorization rule itself.
    // It does NOT contain logic.
    // It simply defines the requirement:
    // "Owner OR Admin can access the resource."
    public class AuthrizeUserPolicyRequirement : IAuthorizationRequirement
    {
        public long? PermissionMask { get; }

        public AuthrizeUserPolicyRequirement(long? permissionMask = null)
        {
            PermissionMask = permissionMask;
        }
    }
}
    