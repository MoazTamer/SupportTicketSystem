using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SupportTicketSystem.BL.DTOs.Comments;
using SupportTicketSystem.BL.Interfaces;
using SupportTicketSystem.Common.Constants;

namespace SupportTicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets/{ticketId:int}/comments")]
[Authorize(Policy = AuthPolicies.AnyAuthenticatedRole)]
public class CommentsController : ControllerBase
{
    private readonly ICommentService _commentService;

    public CommentsController(ICommentService commentService)
    {
        _commentService = commentService;
    }

    [HttpPost]
    [ProducesResponseType(typeof(CommentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<CommentDto>> Add(int ticketId, [FromBody] CreateCommentRequestDto request, CancellationToken ct)
    {
        var comment = await _commentService.AddAsync(ticketId, request, ct);
        return StatusCode(StatusCodes.Status201Created, comment);
    }
}
