using SupportTicketSystem.Common.Constants;
using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.API.Extensions;

public static class AuthorizationPolicyExtensions
{
    public static IServiceCollection AddAppAuthorization(this IServiceCollection services)
    {
        services.AddAuthorization(options =>
        {
            options.AddPolicy(AuthPolicies.AdminOnly, p =>
                p.RequireRole(nameof(UserRole.Admin)));

            options.AddPolicy(AuthPolicies.AgentOrAdmin, p =>
                p.RequireRole(nameof(UserRole.Admin), nameof(UserRole.SupportAgent)));

            options.AddPolicy(AuthPolicies.AnyAuthenticatedRole, p =>
                p.RequireRole(nameof(UserRole.Admin), nameof(UserRole.SupportAgent), nameof(UserRole.Customer)));
        });

        return services;
    }
}
