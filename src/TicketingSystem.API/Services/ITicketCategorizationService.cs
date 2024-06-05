namespace TicketingSystem.API.Services;

public interface ITicketCategorizationService
{
    Task<string> CategorizeTicketAsync(string title, string description);
}
