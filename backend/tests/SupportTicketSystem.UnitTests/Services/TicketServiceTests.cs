using FluentAssertions;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.BL.Services;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Repositories;
using SupportTicketSystem.UnitTests.TestHelpers;
using Xunit;

namespace SupportTicketSystem.UnitTests.Services;

public class TicketServiceTests
{
    [Fact]
    public async Task SearchAsync_Customer_OnlySeesOwnTickets()
    {
        var context = TestDbContextFactory.Create();
        await TestDbContextFactory.SeedBaselineAsync(context); // ticket owned by Customer-A (id 4)

        var uow = new UnitOfWork(context);

        // Customer B (id 5) should see nothing, even though a ticket exists.
        var serviceAsCustomerB = new TicketService(uow, new FakeCurrentUserService(5, UserRole.Customer));
        var resultForB = await serviceAsCustomerB.SearchAsync(new TicketQueryDto());
        resultForB.TotalCount.Should().Be(0);

        // Customer A should see exactly their one ticket.
        var serviceAsCustomerA = new TicketService(uow, new FakeCurrentUserService(4, UserRole.Customer));
        var resultForA = await serviceAsCustomerA.SearchAsync(new TicketQueryDto());
        resultForA.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task SearchAsync_Admin_SeesAllTickets()
    {
        var context = TestDbContextFactory.Create();
        await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new TicketService(uow, new FakeCurrentUserService(1, UserRole.Admin));
        var result = await service.SearchAsync(new TicketQueryDto());

        result.TotalCount.Should().Be(1);
    }

    [Fact]
    public async Task GetByIdAsync_Customer_ThrowsNotFound_ForSomeoneElsesTicket()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context); // owned by Customer A (4)
        var uow = new UnitOfWork(context);

        var service = new TicketService(uow, new FakeCurrentUserService(5, UserRole.Customer)); // Customer B

        var act = async () => await service.GetByIdAsync(ticketId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task GetByIdAsync_SupportAgent_ThrowsNotFound_ForUnassignedTicket()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context); // unassigned
        var uow = new UnitOfWork(context);

        var service = new TicketService(uow, new FakeCurrentUserService(2, UserRole.SupportAgent)); // Agent A

        var act = async () => await service.GetByIdAsync(ticketId);

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task CreateAsync_AlwaysSetsCreatedByToTheCallingUser()
    {
        var context = TestDbContextFactory.Create();
        await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new TicketService(uow, new FakeCurrentUserService(5, UserRole.Customer)); // Customer B

        var created = await service.CreateAsync(new CreateTicketRequestDto
        {
            Title = "New issue",
            Description = "Something is broken",
            Priority = "High"
        });

        created.CreatedByUserId.Should().Be(5);
        created.Status.Should().Be(nameof(TicketStatus.Open));
    }

    [Fact]
    public async Task UpdateStatusAsync_Customer_CannotSkipToInProgress()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context); // Open, owned by Customer A
        var uow = new UnitOfWork(context);

        var ticket = await uow.Tickets.GetByIdAsync(ticketId);
        var rowVersion = Convert.ToBase64String(ticket!.RowVersion);

        var service = new TicketService(uow, new FakeCurrentUserService(4, UserRole.Customer));

        var act = async () => await service.UpdateStatusAsync(ticketId, new UpdateTicketStatusRequestDto
        {
            Status = nameof(TicketStatus.InProgress),
            RowVersion = rowVersion
        });

        await act.Should().ThrowAsync<BusinessRuleException>();
    }

    [Fact]
    public async Task UpdateStatusAsync_Agent_MovingToResolved_SetsResolvedAtUtc()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var adminService = new TicketService(uow, new FakeCurrentUserService(1, UserRole.Admin));
        var afterAssign = await adminService.AssignAsync(ticketId, new AssignTicketRequestDto
        {
            AgentUserId = 2,
            RowVersion = Convert.ToBase64String((await uow.Tickets.GetByIdAsync(ticketId))!.RowVersion)
        });

        var agentService = new TicketService(uow, new FakeCurrentUserService(2, UserRole.SupportAgent));

        var afterInProgress = await agentService.UpdateStatusAsync(ticketId, new UpdateTicketStatusRequestDto
        {
            Status = nameof(TicketStatus.InProgress),
            RowVersion = afterAssign.RowVersion
        });

        var afterResolved = await agentService.UpdateStatusAsync(ticketId, new UpdateTicketStatusRequestDto
        {
            Status = nameof(TicketStatus.Resolved),
            RowVersion = afterInProgress.RowVersion
        });

        afterResolved.Status.Should().Be(nameof(TicketStatus.Resolved));
        afterResolved.ResolvedAtUtc.Should().NotBeNull();
    }

    [Fact]
    public async Task UpdatePriorityAsync_NonAdmin_ThrowsForbidden()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var rowVersion = Convert.ToBase64String((await uow.Tickets.GetByIdAsync(ticketId))!.RowVersion);
        var service = new TicketService(uow, new FakeCurrentUserService(2, UserRole.SupportAgent));

        var act = async () => await service.UpdatePriorityAsync(ticketId, new UpdateTicketPriorityRequestDto
        {
            Priority = nameof(TicketPriority.Critical),
            RowVersion = rowVersion
        });

        await act.Should().ThrowAsync<ForbiddenException>();
    }
}
