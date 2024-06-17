using Akka.Actor;
using MediatR;
using TicketingSystem.API.Actors;
using TicketingSystem.API.Data;
using TicketingSystem.API.Models;
using TicketingSystem.API.Services;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Commands;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly TicketingDbContext _context;
    private readonly ITicketCategorizationService _categorizationService;
    private readonly IActorSystemService _actorSystemService;
    private readonly ILogger<CreateTicketCommandHandler> _logger;

    public CreateTicketCommandHandler(
        TicketingDbContext context,
        ITicketCategorizationService categorizationService,
        IActorSystemService actorSystemService,
        ILogger<CreateTicketCommandHandler> logger)
    {
        _context = context;
        _categorizationService = categorizationService;
        _actorSystemService = actorSystemService;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = request.Title,
            Description = request.Description,
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            SuggestedCategory = await _categorizationService.CategorizeTicketAsync(request.Title, request.Description)
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Ticket {TicketId} created, dispatching notification to actor", ticket.Id);

        // Dispatch notification message to Akka.NET actor
        _actorSystemService.NotificationActor.Tell(new TicketCreatedMessage(ticket.Id, ticket.Title), ActorRefs.NoSender);

        return ticket.Id;
    }
}
