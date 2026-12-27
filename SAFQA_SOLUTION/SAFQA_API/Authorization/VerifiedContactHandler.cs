using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using SAFQA_DL.Interfaces;

namespace SAFQA_API.Authorization;

public sealed class VerifiedContactRequirement : IAuthorizationRequirement;

public sealed class VerifiedContactHandler(IPasswordChangeRepository users): AuthorizationHandler<VerifiedContactRequirement>
{
    protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, VerifiedContactRequirement requirement)
    {
        var id = context.User.FindFirstValue(ClaimTypes.NameIdentifier)
                 ?? context.User.FindFirstValue("sub");
        if (!int.TryParse(id, out var userId)) return;

        // من القاعدة وليس من الـ token: يسري التغيير فوراً
        var channels = await users.GetChannelsAsync(userId);
        if (channels is { EmailVerified: true } or { PhoneVerified: true })
            context.Succeed(requirement);
    }
}
