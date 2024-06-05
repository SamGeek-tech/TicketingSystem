using MediatR;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Commands;

public class UpdateTicketStatusCommand : IRequest<bool>
{
    public Guid TicketId { get; set; }
    public TicketStatus NewStatus { get; set; }
}
