using MediatR;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.API.Data;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Features.Tickets.Queries;

public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, List<TicketDto>>
{
    private readonly TicketingDbContext _context;

    public GetTicketsQueryHandler(TicketingDbContext context)
    {
        _context = context;
    }

    public async Task<List<TicketDto>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        if (request.Status.HasValue)
        {
            // Use stored procedure for filtering by status
            var statusParam = new SqlParameter("@Status", (int)request.Status.Value);
            
            var results = await _context.Database
                .SqlQueryRaw<TicketsByStatusResult>(
                    "EXEC GetTicketsByStatus @Status",
                    statusParam)
                .ToListAsync(cancellationToken);

            return results.Select(r => new TicketDto
            {
                Id = r.Id,
                Title = r.Title,
                Description = r.Description,
                Status = r.Status,
                CreatedAt = r.CreatedAt,
                UpdatedAt = r.UpdatedAt,
                SuggestedCategory = r.SuggestedCategory
            }).ToList();
        }
        else
        {
            // Get all tickets
            var tickets = await _context.Tickets.ToListAsync(cancellationToken);
            
            return tickets.Select(t => new TicketDto
            {
                Id = t.Id,
                Title = t.Title,
                Description = t.Description,
                Status = t.Status,
                CreatedAt = t.CreatedAt,
                UpdatedAt = t.UpdatedAt,
                SuggestedCategory = t.SuggestedCategory
            }).ToList();
        }
    }
}
