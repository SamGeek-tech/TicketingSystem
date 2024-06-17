using Akka.Actor;
using Akka.DependencyInjection;

namespace TicketingSystem.API.Actors;

/// <summary>
/// Service for interacting with the Akka.NET actor system
/// </summary>
public interface IActorSystemService
{
    IActorRef NotificationActor { get; }
}

public class ActorSystemService : IActorSystemService, IDisposable
{
    private readonly ActorSystem _actorSystem;
    private readonly IActorRef _notificationActor;

    public ActorSystemService(IServiceProvider serviceProvider)
    {
        // Create actor system with dependency injection support
        var bootstrap = BootstrapSetup.Create();
        var diSetup = DependencyResolverSetup.Create(serviceProvider);
        var actorSystemSetup = bootstrap.And(diSetup);

        _actorSystem = ActorSystem.Create("TicketingSystem", actorSystemSetup);

        // Create the notification actor
        var notificationActorProps = DependencyResolver.For(_actorSystem).Props<NotificationActor>();
        _notificationActor = _actorSystem.ActorOf(notificationActorProps, "notification-actor");
    }

    public IActorRef NotificationActor => _notificationActor;

    public void Dispose()
    {
        _actorSystem?.Terminate().Wait();
    }
}
