using MediatR;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Commands;

public class CreateTicketCommand : IRequest<Guid>
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}
