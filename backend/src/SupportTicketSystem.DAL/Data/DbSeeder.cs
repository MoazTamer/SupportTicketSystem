using SupportTicketSystem.Common.Enums;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (context.Users.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var admin = new User
        {
            FirstName = "System",
            LastName = "Admin",
            Email = "admin@supportdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            CreatedAtUtc = now
        };

        var agent1 = new User
        {
            FirstName = "Sara",
            LastName = "Ahmed",
            Email = "agent1@supportdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Agent@123"),
            Role = UserRole.SupportAgent,
            CreatedAtUtc = now
        };

        var agent2 = new User
        {
            FirstName = "Omar",
            LastName = "Khaled",
            Email = "agent2@supportdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Agent@123"),
            Role = UserRole.SupportAgent,
            CreatedAtUtc = now
        };

        var customer1 = new User
        {
            FirstName = "Mona",
            LastName = "Youssef",
            Email = "customer1@supportdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
            Role = UserRole.Customer,
            CreatedAtUtc = now
        };

        var customer2 = new User
        {
            FirstName = "Khaled",
            LastName = "Ibrahim",
            Email = "customer2@supportdesk.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Customer@123"),
            Role = UserRole.Customer,
            CreatedAtUtc = now
        };

        context.Users.AddRange(admin, agent1, agent2, customer1, customer2);
        await context.SaveChangesAsync();

        var tickets = new List<Ticket>
        {
            new()
            {
                Title = "Cannot log in to my account",
                Description = "I keep getting 'invalid credentials' even though my password is correct.",
                Status = TicketStatus.Open,
                Priority = TicketPriority.High,
                CreatedByUserId = customer1.Id,
                CreatedAtUtc = now.AddDays(-3),
                UpdatedAtUtc = now.AddDays(-3)
            },
            new()
            {
                Title = "Invoice #4521 shows wrong amount",
                Description = "The invoice total does not match what was agreed in the contract.",
                Status = TicketStatus.InProgress,
                Priority = TicketPriority.Critical,
                CreatedByUserId = customer1.Id,
                AssignedAgentId = agent1.Id,
                CreatedAtUtc = now.AddDays(-2),
                UpdatedAtUtc = now.AddHours(-5)
            },
            new()
            {
                Title = "Feature request: dark mode",
                Description = "Would love a dark theme option in the dashboard.",
                Status = TicketStatus.Open,
                Priority = TicketPriority.Low,
                CreatedByUserId = customer2.Id,
                CreatedAtUtc = now.AddDays(-1),
                UpdatedAtUtc = now.AddDays(-1)
            },
            new()
            {
                Title = "Export to CSV fails on large datasets",
                Description = "Exporting more than 10,000 rows times out with a 500 error.",
                Status = TicketStatus.Resolved,
                Priority = TicketPriority.High,
                CreatedByUserId = customer2.Id,
                AssignedAgentId = agent2.Id,
                CreatedAtUtc = now.AddDays(-6),
                UpdatedAtUtc = now.AddDays(-4),
                ResolvedAtUtc = now.AddDays(-4)
            },
            new()
            {
                Title = "Password reset email never arrives",
                Description = "Requested a reset 3 times, nothing in inbox or spam.",
                Status = TicketStatus.Closed,
                Priority = TicketPriority.Medium,
                CreatedByUserId = customer1.Id,
                AssignedAgentId = agent1.Id,
                CreatedAtUtc = now.AddDays(-10),
                UpdatedAtUtc = now.AddDays(-8),
                ResolvedAtUtc = now.AddDays(-9),
                ClosedAtUtc = now.AddDays(-8)
            }
        };

        context.Tickets.AddRange(tickets);
        await context.SaveChangesAsync();

        var invoiceTicket = tickets[1];

        context.TicketActivities.AddRange(
            new TicketActivity
            {
                TicketId = invoiceTicket.Id,
                ActorUserId = admin.Id,
                ActivityType = ActivityType.AssigneeChanged,
                OldValue = null,
                NewValue = $"{agent1.FirstName} {agent1.LastName}",
                CreatedAtUtc = now.AddDays(-2).AddHours(1)
            },
            new TicketActivity
            {
                TicketId = invoiceTicket.Id,
                ActorUserId = agent1.Id,
                ActivityType = ActivityType.StatusChanged,
                OldValue = nameof(TicketStatus.Open),
                NewValue = nameof(TicketStatus.InProgress),
                CreatedAtUtc = now.AddDays(-2).AddHours(2)
            }
        );

        context.Comments.Add(new Comment
        {
            TicketId = invoiceTicket.Id,
            AuthorUserId = agent1.Id,
            Content = "Looking into the billing discrepancy now, will update within the hour.",
            CreatedAtUtc = now.AddHours(-5)
        });

        context.TimeEntries.Add(new TimeEntry
        {
            TicketId = invoiceTicket.Id,
            AgentUserId = agent1.Id,
            WorkDate = DateOnly.FromDateTime(now.AddHours(-5)),
            DurationMinutes = 45,
            Description = "Reviewed billing records against contract terms.",
            CreatedAtUtc = now.AddHours(-5)
        });

        await context.SaveChangesAsync();
    }
}
