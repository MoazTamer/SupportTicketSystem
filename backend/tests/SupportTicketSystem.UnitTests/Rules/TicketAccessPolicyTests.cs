using FluentAssertions;
using SupportTicketSystem.BL.Rules;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Entities;
using Xunit;

namespace SupportTicketSystem.UnitTests.Rules;

public class TicketAccessPolicyTests
{
    private static Ticket MakeTicket(int createdByUserId, int? assignedAgentId) => new()
    {
        Id = 99,
        CreatedByUserId = createdByUserId,
        AssignedAgentId = assignedAgentId
    };

    [Fact]
    public void Admin_CanAccessAnyTicket()
    {
        var ticket = MakeTicket(createdByUserId: 1, assignedAgentId: 2);
        TicketAccessPolicy.CanAccess(UserRole.Admin, currentUserId: 999, ticket).Should().BeTrue();
    }

    [Fact]
    public void Customer_CanAccessTheirOwnTicket()
    {
        var ticket = MakeTicket(createdByUserId: 5, assignedAgentId: 2);
        TicketAccessPolicy.CanAccess(UserRole.Customer, currentUserId: 5, ticket).Should().BeTrue();
    }

    [Fact]
    public void Customer_CannotAccessSomeoneElsesTicket()
    {
        var ticket = MakeTicket(createdByUserId: 5, assignedAgentId: 2);
        TicketAccessPolicy.CanAccess(UserRole.Customer, currentUserId: 6, ticket).Should().BeFalse();
    }

    [Fact]
    public void SupportAgent_CanAccessATicketAssignedToThem()
    {
        var ticket = MakeTicket(createdByUserId: 5, assignedAgentId: 7);
        TicketAccessPolicy.CanAccess(UserRole.SupportAgent, currentUserId: 7, ticket).Should().BeTrue();
    }

    [Fact]
    public void SupportAgent_CannotAccessAnUnassignedTicket()
    {
        var ticket = MakeTicket(createdByUserId: 5, assignedAgentId: null);
        TicketAccessPolicy.CanAccess(UserRole.SupportAgent, currentUserId: 7, ticket).Should().BeFalse();
    }

    [Fact]
    public void SupportAgent_CannotAccessATicketAssignedToSomeoneElse()
    {
        var ticket = MakeTicket(createdByUserId: 5, assignedAgentId: 7);
        TicketAccessPolicy.CanAccess(UserRole.SupportAgent, currentUserId: 8, ticket).Should().BeFalse();
    }
}
