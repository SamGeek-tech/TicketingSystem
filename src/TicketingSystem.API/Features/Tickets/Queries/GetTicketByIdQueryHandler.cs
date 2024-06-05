using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.API.Data;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Queries;

public class GetTicketByIdQueryHandler : IRequestHandler<GetTicketByIdQuery, TicketDto?>
{
    private readonly TicketingDbContext _context;

    public GetTicketByIdQueryHandler(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<TicketDto?> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket == null)
            return null;

        return new TicketDto
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt,
            SuggestedCategory = ticket.SuggestedCategory
        };
    }
}
