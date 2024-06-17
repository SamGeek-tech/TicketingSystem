using Akka.Actor;
using Akka.Event;
using TicketingSystem.API.Services;

namespace TicketingSystem.API.Actors;

/// <summary>
/// Actor responsible for handling ticket notification messages
/// </summary>
public class NotificationActor : ReceiveActor
{
    private readonly IEmailService _emailService;
    private readonly ILogger<NotificationActor> _logger;

    public NotificationActor(IEmailService emailService, ILogger<NotificationActor> logger)
    {
        _emailService = emailService;
        _logger = logger;

        Receive<TicketCreatedMessage>(HandleTicketCreated);
        Receive<TicketStatusChangedMessage>(HandleTicketStatusChanged);
    }

    private void HandleTicketCreated(TicketCreatedMessage message)
    {
        _logger.LogInformation("NotificationActor received TicketCreatedMessage for Ticket {TicketId}", message.TicketId);

        try
        {
            // Send email notification asynchronously
            var emailTask = _emailService.SendTicketCreatedNotificationAsync(message.TicketId, message.Title);
            emailTask.ContinueWith(task =>
            {
                if (task.IsCompletedSuccessfully)
                {
                    _logger.LogInformation("Email sent successfully for Ticket {TicketId}", message.TicketId);
                }
                else if (task.IsFaulted)
                {
                    _logger.LogError(task.Exception, "Email failed for Ticket {TicketId}", message.TicketId);
                }
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending ticket created notification for Ticket {TicketId}", message.TicketId);
        }
    }

    private void HandleTicketStatusChanged(TicketStatusChangedMessage message)
    {
        _logger.LogInformation("NotificationActor received TicketStatusChangedMessage for Ticket {TicketId}", message.TicketId);
        // Future: Implement status change notifications
    }

    protected override void PreStart()
    {
        _logger.LogInformation("NotificationActor started");
        base.PreStart();
    }

    protected override void PostStop()
    {
        _logger.LogInformation("NotificationActor stopped");
        base.PostStop();
    }
}

/// <summary>
/// Message sent when a ticket is created
/// </summary>
public record TicketCreatedMessage(Guid TicketId, string Title);

/// <summary>
/// Message sent when a ticket status changes
/// </summary>
public record TicketStatusChangedMessage(Guid TicketId, string OldStatus, string NewStatus);

/// <summary>
/// Message sent when email is successfully sent
/// </summary>
public record EmailSentMessage(Guid TicketId);

/// <summary>
/// Message sent when email sending fails
/// </summary>
public record EmailFailedMessage(Guid TicketId, Exception Exception);
