using Microsoft.EntityFrameworkCore;
using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Data;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.UnitTests.TestHelpers;

public static class TestDbContextFactory
{
    /// <summary>A fresh, isolated in-memory database (unique name per call) so tests never bleed into each other.</summary>
    public static AppDbContext Create()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>
    /// Seeds: Admin(1), Agent-A(2), Agent-B(3), Customer-A(4), Customer-B(5),
    /// and one Open ticket created by Customer-A, unassigned.
    /// Returns the created ticket's Id.
    /// </summary>
    public static async Task<int> SeedBaselineAsync(AppDbContext context)
    {
        var users = new[]
        {
            new User { Id = 1, FirstName = "Sys", LastName = "Admin", Email = "admin@test.local", PasswordHash = "x", Role = UserRole.Admin, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
            new User { Id = 2, FirstName = "Agent", LastName = "A", Email = "agentA@test.local", PasswordHash = "x", Role = UserRole.SupportAgent, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
            new User { Id = 3, FirstName = "Agent", LastName = "B", Email = "agentB@test.local", PasswordHash = "x", Role = UserRole.SupportAgent, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
            new User { Id = 4, FirstName = "Customer", LastName = "A", Email = "custA@test.local", PasswordHash = "x", Role = UserRole.Customer, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
            new User { Id = 5, FirstName = "Customer", LastName = "B", Email = "custB@test.local", PasswordHash = "x", Role = UserRole.Customer, IsActive = true, CreatedAtUtc = DateTime.UtcNow },
        };
        context.Users.AddRange(users);
        await context.SaveChangesAsync();

        var ticket = new Ticket
        {
            Title = "Baseline ticket",
            Description = "Seeded for tests",
            Status = TicketStatus.Open,
            Priority = TicketPriority.Medium,
            CreatedByUserId = 4,
            CreatedAtUtc = DateTime.UtcNow,
            UpdatedAtUtc = DateTime.UtcNow,
            RowVersion = new byte[] { 0, 0, 0, 0, 0, 0, 0, 1 }
        };
        context.Tickets.Add(ticket);
        await context.SaveChangesAsync();

        return ticket.Id;
    }
}
