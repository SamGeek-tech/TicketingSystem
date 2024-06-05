namespace TicketingSystem.API.Services;

public interface IEmailService
{
    Task SendTicketCreatedNotificationAsync(Guid ticketId, string ticketTitle);
}
