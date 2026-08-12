using FluentAssertions;
using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.DTOs.TimeEntries;
using SupportTicketSystem.BL.Services;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.Common.Exceptions;
using SupportTicketSystem.DAL.Repositories;
using SupportTicketSystem.UnitTests.TestHelpers;
using Xunit;

namespace SupportTicketSystem.UnitTests.Services;

public class CommentServiceTests
{
    [Fact]
    public async Task AddAsync_Owner_CanCommentOnTheirOwnTicket()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new CommentService(uow, new FakeCurrentUserService(4, UserRole.Customer)); // owner

        var comment = await service.AddAsync(ticketId, new CreateCommentRequestDto { Content = "Any update?" });

        comment.Content.Should().Be("Any update?");
    }

    [Fact]
    public async Task AddAsync_UnrelatedCustomer_ThrowsNotFound()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new CommentService(uow, new FakeCurrentUserService(5, UserRole.Customer)); // NOT the owner

        var act = async () => await service.AddAsync(ticketId, new CreateCommentRequestDto { Content = "Sneaky" });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task AddAsync_EmptyContent_ThrowsBusinessRuleException()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new CommentService(uow, new FakeCurrentUserService(4, UserRole.Customer));

        var act = async () => await service.AddAsync(ticketId, new CreateCommentRequestDto { Content = "   " });

        await act.Should().ThrowAsync<BusinessRuleException>();
    }
}

public class TimeEntryServiceTests
{
    [Fact]
    public async Task AddAsync_Customer_IsAlwaysForbidden_EvenOnTheirOwnTicket()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        var service = new TimeEntryService(uow, new FakeCurrentUserService(4, UserRole.Customer)); // owner, but wrong role

        var act = async () => await service.AddAsync(ticketId, new CreateTimeEntryRequestDto
        {
            WorkDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DurationMinutes = 30
        });

        await act.Should().ThrowAsync<ForbiddenException>();
    }

    [Fact]
    public async Task AddAsync_UnassignedAgent_ThrowsNotFound()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context); // unassigned
        var uow = new UnitOfWork(context);

        var service = new TimeEntryService(uow, new FakeCurrentUserService(2, UserRole.SupportAgent));

        var act = async () => await service.AddAsync(ticketId, new CreateTimeEntryRequestDto
        {
            WorkDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DurationMinutes = 30
        });

        await act.Should().ThrowAsync<NotFoundException>();
    }

    [Fact]
    public async Task AddAsync_InvalidDuration_ThrowsBusinessRuleException()
    {
        var context = TestDbContextFactory.Create();
        var ticketId = await TestDbContextFactory.SeedBaselineAsync(context);
        var uow = new UnitOfWork(context);

        // Assign to Agent A (id 2) directly through the DbContext to isolate this test from TicketService.
        var ticket = await uow.Tickets.GetByIdAsync(ticketId);
        ticket!.AssignedAgentId = 2;
        await uow.SaveChangesAsync();

        var service = new TimeEntryService(uow, new FakeCurrentUserService(2, UserRole.SupportAgent));

        var act = async () => await service.AddAsync(ticketId, new CreateTimeEntryRequestDto
        {
            WorkDate = DateOnly.FromDateTime(DateTime.UtcNow),
            DurationMinutes = 0
        });

        await act.Should().ThrowAsync<BusinessRuleException>();
    }
}
