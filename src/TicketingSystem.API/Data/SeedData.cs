using Microsoft.EntityFrameworkCore;
using TicketingSystem.API.Models;
using TicketingSystem.Shared;

namespace TicketingSystem.API.Data;

public static class SeedData
{
    public static void Initialize(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var context = provider.GetRequiredService<TicketingDbContext>();

        // If there are any tickets, assume DB has been seeded
        if (context.Tickets.Any())
        {
            return;
        }

        var now = DateTime.UtcNow;

        var tickets = new[]
        {
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Example: Cannot log in",
                Description = "User reports they cannot log into the application using valid credentials.",
                Status = TicketStatus.New,
                CreatedAt = now.AddDays(-2),
                UpdatedAt = now.AddDays(-1),
                SuggestedCategory = "Authentication"
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Example: Error saving profile",
                Description = "An exception occurs when saving user profile changes.",
                Status = TicketStatus.InProgress,
                CreatedAt = now.AddDays(-5),
                UpdatedAt = now.AddDays(-1),
                SuggestedCategory = "Profile"
            },
            new Ticket
            {
                Id = Guid.NewGuid(),
                Title = "Example: UI layout breaks on mobile",
                Description = "Certain pages have layout issues on small screens.",
                Status = TicketStatus.New,
                CreatedAt = now,
                UpdatedAt = now,
                SuggestedCategory = "UI"
            }
        };

        context.Tickets.AddRange(tickets);
        context.SaveChanges();
    }
}