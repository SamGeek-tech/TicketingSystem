using MediatR;
using TicketingSystem.API.Data;
using TicketingSystem.API.Models;
using TicketingSystem.API.Services;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Commands;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, Guid>
{
    private readonly TicketingDbContext _context;
    private readonly IEmailService _emailService;
    private readonly ITicketCategorizationService _categorizationService;

    public CreateTicketCommandHandler(TicketingDbContext context, IEmailService emailService, ITicketCategorizationService categorizationService)
    {
        _context = context;
        _emailService = emailService;
        _categorizationService = categorizationService;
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

        // Send notification email
        await _emailService.SendTicketCreatedNotificationAsync(ticket.Id, ticket.Title);

        return ticket.Id;
    }
}
