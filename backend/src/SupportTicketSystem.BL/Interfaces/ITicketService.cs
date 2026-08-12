using SupportTicketSystem.BL.DTOs;
using SupportTicketSystem.BL.DTOs.Tickets;

namespace SupportTicketSystem.BL.Interfaces;

public interface ITicketService
{
    Task<PagedResultDto<TicketListItemDto>> SearchAsync(TicketQueryDto query, CancellationToken ct = default);

    Task<TicketDetailDto> GetByIdAsync(int id, CancellationToken ct = default);

    Task<TicketDetailDto> CreateAsync(CreateTicketRequestDto request, CancellationToken ct = default);

    Task<TicketDetailDto> UpdateStatusAsync(int id, UpdateTicketStatusRequestDto request, CancellationToken ct = default);

    Task<TicketDetailDto> UpdatePriorityAsync(int id, UpdateTicketPriorityRequestDto request, CancellationToken ct = default);

    Task<TicketDetailDto> AssignAsync(int id, AssignTicketRequestDto request, CancellationToken ct = default);
}
