using MediatR;
using Microsoft.AspNetCore.Mvc;
using TicketingSystem.API.Features.Tickets.Commands;
using TicketingSystem.API.Features.Tickets.Queries;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Create a new ticket
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateTicket([FromBody] CreateTicketRequest request)
    {
        var command = new CreateTicketCommand
        {
            Title = request.Title,
            Description = request.Description
        };

        var ticketId = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetTicketById), new { id = ticketId }, ticketId);
    }

    /// <summary>
    /// Get a ticket by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TicketDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTicketById(Guid id)
    {
        var query = new GetTicketByIdQuery { TicketId = id };
        var ticket = await _mediator.Send(query);

        if (ticket == null)
            return NotFound();

        return Ok(ticket);
    }

    /// <summary>
    /// Get all tickets, optionally filtered by status
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<TicketDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTickets([FromQuery] TicketStatus? status = null)
    {
        var query = new GetTicketsQuery { Status = status };
        var tickets = await _mediator.Send(query);
        return Ok(tickets);
    }

    /// <summary>
    /// Update ticket status
    /// </summary>
    [HttpPut("{id}/status")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateTicketStatus(Guid id, [FromBody] UpdateTicketStatusRequest request)
    {
        var command = new UpdateTicketStatusCommand
        {
            TicketId = id,
            NewStatus = request.Status
        };

        var success = await _mediator.Send(command);

        if (!success)
            return NotFound();

        return NoContent();
    }
}
