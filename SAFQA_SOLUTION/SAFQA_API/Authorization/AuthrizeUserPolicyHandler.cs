using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace SAFQA_API.Authorization
{
    public class AuthrizeUserPolicyHandler : AuthorizationHandler<AuthrizeUserPolicyRequirement, int>
    {
        // This authorization handler enforces the ownership rule for user resources.
        // It checks whether the current user is either:
        // - An Admin (full access)
        // do everything
        // - Staff the manager in the system do 
        //ManageCategories
        //ManageOrders
        //ManagePurchases
        //ManageDeliveries
        //ManageSuppliers

        // - The owner of the user record being requested do 
        // nothing in the system just can view their own information
        // and buy things

        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context,
       AuthrizeUserPolicyRequirement requirement,
       int internalUserId)
        {
            // Admin override
            if (context.User.IsInRole("2"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            // Staff check
            if (context.User.IsInRole("3") && requirement.PermissionMask.HasValue) { 

                var permissionMaskClaim = context.User.FindFirst("permission_mask")?.Value;

                if (!long.TryParse(permissionMaskClaim, out long pMask))
                    return Task.CompletedTask;

                if ((pMask & requirement.PermissionMask.Value) == requirement.PermissionMask.Value)
                    context.Succeed(requirement);
                else
                    return Task.CompletedTask;

            }

            // Ownership check
            var userId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (int.TryParse(userId, out int authenticatedUserId) && authenticatedUserId == internalUserId)
            {
                context.Succeed(requirement);
            }

            return Task.CompletedTask;
        }
    }
}
