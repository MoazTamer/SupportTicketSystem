using FluentAssertions;
using SupportTicketSystem.BL.Rules;
using SupportTicketSystem.Common.Enums;
using Xunit;

namespace SupportTicketSystem.UnitTests.Rules;

public class TicketStatusTransitionRulesTests
{
    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Open)]
    [InlineData(TicketStatus.Resolved, TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open)]
    public void IsGenerallyAllowed_ReturnsTrue_ForValidTransitions(TicketStatus from, TicketStatus to)
    {
        TicketStatusTransitionRules.IsGenerallyAllowed(from, to).Should().BeTrue();
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.Resolved)]     // can't skip InProgress
    [InlineData(TicketStatus.Open, TicketStatus.Closed)]        // can't skip straight to closed
    [InlineData(TicketStatus.Closed, TicketStatus.InProgress)]  // closed can only reopen to Open
    [InlineData(TicketStatus.Closed, TicketStatus.Resolved)]
    [InlineData(TicketStatus.Open, TicketStatus.Open)]          // no-op transition
    public void IsGenerallyAllowed_ReturnsFalse_ForInvalidTransitions(TicketStatus from, TicketStatus to)
    {
        TicketStatusTransitionRules.IsGenerallyAllowed(from, to).Should().BeFalse();
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open)] // admin override
    public void Admin_CanPerformAnyGenerallyAllowedTransition(TicketStatus from, TicketStatus to)
    {
        TicketStatusTransitionRules.IsAllowedForRole(UserRole.Admin, from, to).Should().BeTrue();
    }

    [Fact]
    public void SupportAgent_CannotReopenAClosedTicket()
    {
        TicketStatusTransitionRules.IsAllowedForRole(UserRole.SupportAgent, TicketStatus.Closed, TicketStatus.Open)
            .Should().BeFalse();
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.Resolved, TicketStatus.Closed)]
    public void SupportAgent_CanPerformNormalWorkflowTransitions(TicketStatus from, TicketStatus to)
    {
        TicketStatusTransitionRules.IsAllowedForRole(UserRole.SupportAgent, from, to).Should().BeTrue();
    }

    [Fact]
    public void Customer_CanOnlyCloseAResolvedTicket()
    {
        TicketStatusTransitionRules.IsAllowedForRole(UserRole.Customer, TicketStatus.Resolved, TicketStatus.Closed)
            .Should().BeTrue();
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketStatus.InProgress)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Resolved)]
    [InlineData(TicketStatus.InProgress, TicketStatus.Open)]
    [InlineData(TicketStatus.Closed, TicketStatus.Open)]
    public void Customer_CannotPerformAnyOtherTransition(TicketStatus from, TicketStatus to)
    {
        TicketStatusTransitionRules.IsAllowedForRole(UserRole.Customer, from, to).Should().BeFalse();
    }
}
