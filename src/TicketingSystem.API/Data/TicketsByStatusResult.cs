using TicketingSystem.Shared;

namespace TicketingSystem.API.Data;

public class TicketsByStatusResult
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? SuggestedCategory { get; set; }
}
