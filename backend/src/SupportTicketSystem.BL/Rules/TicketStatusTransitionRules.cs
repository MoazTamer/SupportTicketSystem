using SupportTicketSystem.Common.Enums;

namespace SupportTicketSystem.BL.Rules;

public static class TicketStatusTransitionRules
{
    private static readonly Dictionary<TicketStatus, TicketStatus[]> GeneralGraph = new()
    {
        [TicketStatus.Open] = new[] { TicketStatus.InProgress },
        [TicketStatus.InProgress] = new[] { TicketStatus.Open, TicketStatus.Resolved },
        [TicketStatus.Resolved] = new[] { TicketStatus.InProgress, TicketStatus.Closed },
        [TicketStatus.Closed] = new[] { TicketStatus.Open }
    };

    public static bool IsGenerallyAllowed(TicketStatus from, TicketStatus to)
    {
        if (from == to) return false;
        return GeneralGraph.TryGetValue(from, out var targets) && targets.Contains(to);
    }

    public static bool IsAllowedForRole(UserRole role, TicketStatus from, TicketStatus to)
    {
        if (!IsGenerallyAllowed(from, to)) return false;

        return role switch
        {
            UserRole.Admin => true,
            UserRole.SupportAgent => from != TicketStatus.Closed,
            UserRole.Customer => from == TicketStatus.Resolved && to == TicketStatus.Closed,
            _ => false
        };
    }
}
