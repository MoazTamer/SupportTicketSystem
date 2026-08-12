using SupportTicketSystem.BL.DTOs.TimeEntries;

namespace SupportTicketSystem.BL.Interfaces;

public interface ITimeEntryService
{
    Task<TimeEntryDto> AddAsync(int ticketId, CreateTimeEntryRequestDto request, CancellationToken ct = default);
}
