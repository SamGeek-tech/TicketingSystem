using MediatR;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.API.Data;

namespace TicketingSystem.API.Features.Tickets.Commands;

public class UpdateTicketStatusCommandHandler : IRequestHandler<UpdateTicketStatusCommand, bool>
{
    private readonly TicketingDbContext _context;

    public UpdateTicketStatusCommandHandler(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<bool> Handle(UpdateTicketStatusCommand request, CancellationToken cancellationToken)
    {
        var ticket = await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == request.TicketId, cancellationToken);

        if (ticket == null)
            return false;

        ticket.Status = request.NewStatus;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
