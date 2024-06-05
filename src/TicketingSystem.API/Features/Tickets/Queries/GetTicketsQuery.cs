using MediatR;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Queries;

public class GetTicketsQuery : IRequest<List<TicketDto>>
{
    public TicketStatus? Status { get; set; }
}
