using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.BL.Rules;

public static class TicketAccessPolicy
{
    public static bool CanAccess(UserRole role, int currentUserId, Ticket ticket) => role switch
    {
        UserRole.Admin => true,
        UserRole.Customer => ticket.CreatedByUserId == currentUserId,
        UserRole.SupportAgent => ticket.AssignedAgentId == currentUserId,
        _ => false
    };
}
