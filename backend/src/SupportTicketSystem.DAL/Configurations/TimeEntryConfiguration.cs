using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SupportTicketSystem.DAL.Entities;

namespace SupportTicketSystem.DAL.Configurations;

public class TimeEntryConfiguration : IEntityTypeConfiguration<TimeEntry>
{
    public void Configure(EntityTypeBuilder<TimeEntry> builder)
    {
        builder.ToTable("TimeEntries");
        builder.HasKey(te => te.Id);

        builder.Property(te => te.Description).HasMaxLength(1000);
        builder.Property(te => te.DurationMinutes).IsRequired();

        builder.HasOne(te => te.AgentUser)
            .WithMany(u => u.TimeEntries)
            .HasForeignKey(te => te.AgentUserId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(te => te.TicketId);
    }
}
