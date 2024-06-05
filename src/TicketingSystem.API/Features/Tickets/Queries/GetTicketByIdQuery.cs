using MediatR;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Queries;

public class GetTicketByIdQuery : IRequest<TicketDto?>
{
    public Guid TicketId { get; set; }
}
