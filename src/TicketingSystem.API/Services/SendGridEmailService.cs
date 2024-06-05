using SendGrid;
using SendGrid.Helpers.Mail;

namespace TicketingSystem.API.Services;

public class SendGridEmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<SendGridEmailService> _logger;

    public SendGridEmailService(IConfiguration configuration, ILogger<SendGridEmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task SendTicketCreatedNotificationAsync(Guid ticketId, string ticketTitle)
    {
        var apiKey = _configuration["SendGrid:ApiKey"];
        
        if (string.IsNullOrEmpty(apiKey))
        {
            _logger.LogWarning("SendGrid API key not configured. Email notification skipped.");
            return;
        }

        var client = new SendGridClient(apiKey);
        var from = new EmailAddress(
            _configuration["SendGrid:FromEmail"] ?? "noreply@ticketing.com",
            _configuration["SendGrid:FromName"] ?? "Ticketing System"
        );
        var to = new EmailAddress(
            _configuration["SendGrid:ToEmail"] ?? "admin@ticketing.com"
        );
        var subject = $"New Ticket Created: {ticketTitle}";
        var plainTextContent = $"A new ticket has been created.\n\nTicket ID: {ticketId}\nTitle: {ticketTitle}";
        var htmlContent = $"<strong>A new ticket has been created.</strong><br/><br/>Ticket ID: {ticketId}<br/>Title: {ticketTitle}";
        
        var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

        try
        {
            var response = await client.SendEmailAsync(msg);
            
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation("Email notification sent successfully for ticket {TicketId}", ticketId);
            }
            else
            {
                _logger.LogWarning("Failed to send email notification for ticket {TicketId}. Status: {StatusCode}", 
                    ticketId, response.StatusCode);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending email notification for ticket {TicketId}", ticketId);
        }
    }
}
