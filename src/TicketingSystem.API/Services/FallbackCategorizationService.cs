namespace TicketingSystem.API.Services;

/// <summary>
/// Fallback categorization service using keyword matching
/// Used when AI is disabled or as a backup when AI fails
/// </summary>
public class FallbackCategorizationService : ITicketCategorizationService
{
    private readonly ILogger<FallbackCategorizationService> _logger;

    public FallbackCategorizationService(ILogger<FallbackCategorizationService> logger)
    {
        _logger = logger;
    }

    public Task<string> CategorizeTicketAsync(string title, string description)
    {
        _logger.LogInformation("Using fallback categorization for ticket: {Title}", title);

        var text = (title + " " + description).ToLowerInvariant();

        // Hardware issues
        if (text.Contains("printer") || text.Contains("monitor") || text.Contains("laptop") || 
            text.Contains("mouse") || text.Contains("keyboard") || text.Contains("hardware") ||
            text.Contains("device") || text.Contains("screen") || text.Contains("display"))
        {
            return Task.FromResult("Hardware");
        }
        
        // Access and authentication
        if (text.Contains("password") || text.Contains("login") || text.Contains("access") || 
            text.Contains("account") || text.Contains("authentication") || text.Contains("locked") ||
            text.Contains("reset") || text.Contains("unlock") || text.Contains("credentials"))
        {
            return Task.FromResult("Access/Auth");
        }

        // Network issues
        if (text.Contains("internet") || text.Contains("wifi") || text.Contains("connection") || 
            text.Contains("slow") || text.Contains("network") || text.Contains("vpn") ||
            text.Contains("ethernet") || text.Contains("connectivity") || text.Contains("offline"))
        {
            return Task.FromResult("Network");
        }

        // Billing
        if (text.Contains("bill") || text.Contains("invoice") || text.Contains("payment") ||
            text.Contains("charge") || text.Contains("subscription") || text.Contains("refund") ||
            text.Contains("pricing") || text.Contains("cost"))
        {
            return Task.FromResult("Billing");
        }

        // Software issues
        if (text.Contains("bug") || text.Contains("error") || text.Contains("crash") ||
            text.Contains("software") || text.Contains("application") || text.Contains("app") ||
            text.Contains("program") || text.Contains("install") || text.Contains("update") ||
            text.Contains("freeze") || text.Contains("hang"))
        {
            return Task.FromResult("Software");
        }

        return Task.FromResult("General");
    }
}
