using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.BL.DTOs;
using SupportTicketSystem.BL.DTOs.Tickets;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Constants;

namespace SupportTicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets")]
[Authorize(Policy = AuthPolicies.AnyAuthenticatedRole)]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpGet]
    [ProducesResponseType(typeof(PagedResultDto<TicketListItemDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<PagedResultDto<TicketListItemDto>>> Search([FromQuery] TicketQueryDto query, CancellationToken ct)
        => Ok(await _ticketService.SearchAsync(query, ct));

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(TicketDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TicketDetailDto>> GetById(int id, CancellationToken ct)
        => Ok(await _ticketService.GetByIdAsync(id, ct));

    [HttpPost]
    [ProducesResponseType(typeof(TicketDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TicketDetailDto>> Create([FromBody] CreateTicketRequestDto request, CancellationToken ct)
    {
        var ticket = await _ticketService.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ticket);
    }

   [HttpPut("{id:int}/status")]
    [ProducesResponseType(typeof(TicketDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailDto>> UpdateStatus(int id, [FromBody] UpdateTicketStatusRequestDto request, CancellationToken ct)
        => Ok(await _ticketService.UpdateStatusAsync(id, request, ct));

    [HttpPut("{id:int}/priority")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType(typeof(TicketDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailDto>> UpdatePriority(int id, [FromBody] UpdateTicketPriorityRequestDto request, CancellationToken ct)
        => Ok(await _ticketService.UpdatePriorityAsync(id, request, ct));

    [HttpPut("{id:int}/assign")]
    [Authorize(Policy = AuthPolicies.AdminOnly)]
    [ProducesResponseType(typeof(TicketDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<TicketDetailDto>> Assign(int id, [FromBody] AssignTicketRequestDto request, CancellationToken ct)
        => Ok(await _ticketService.AssignAsync(id, request, ct));
}
