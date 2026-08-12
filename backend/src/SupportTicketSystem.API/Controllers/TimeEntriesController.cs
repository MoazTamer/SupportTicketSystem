using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.BL.DTOs.TimeEntries;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Constants;

namespace SupportTicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/time-entries")]
[Authorize(Policy = AuthPolicies.AgentOrAdmin)]
public class TimeEntriesController : ControllerBase
{
    private readonly ITimeEntryService _timeEntryService;

    public TimeEntriesController(ITimeEntryService timeEntryService)
    {
        _timeEntryService = timeEntryService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(TimeEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TimeEntryDto>> Add(int ticketId, [FromBody] CreateTimeEntryRequestDto request, CancellationToken ct)
    {
        var entry = await _timeEntryService.AddAsync(ticketId, request, ct);
        return StatusCode(StatusCodes.Status201Created, entry);
    }
}
