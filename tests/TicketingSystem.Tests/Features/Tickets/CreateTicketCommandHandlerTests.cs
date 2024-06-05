using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using TicketingSystem.API.Data;
using TicketingSystem.API.Features.Tickets.Commands;
using TicketingSystem.API.Services;
using TicketingSystem.Shared;

namespace TicketingSystem.Tests.Features.Tickets;

public class CreateTicketCommandHandlerTests
{
    private readonly TicketingDbContext _context;
    private readonly Mock<IEmailService> _emailServiceMock;
    private readonly Mock<ITicketCategorizationService> _categorizationServiceMock;
    private readonly CreateTicketCommandHandler _handler;

    public CreateTicketCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TicketingDbContext(options);
        _emailServiceMock = new Mock<IEmailService>();
        _categorizationServiceMock = new Mock<ITicketCategorizationService>();
        _categorizationServiceMock.Setup(x => x.CategorizeTicketAsync(It.IsAny<string>(), It.IsAny<string>()))
            .ReturnsAsync("General");

        _handler = new CreateTicketCommandHandler(_context, _emailServiceMock.Object, _categorizationServiceMock.Object);
    }

    [Fact]
    public async Task Handle_ValidCommand_CreatesTicketAndReturnsId()
    {
        // Arrange
        var command = new CreateTicketCommand
        {
            Title = "Test Ticket",
            Description = "This is a test ticket"
        };

        // Act
        var ticketId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        ticketId.Should().NotBeEmpty();
        
        var ticket = await _context.Tickets.FindAsync(ticketId);
        ticket.Should().NotBeNull();
        ticket!.Title.Should().Be("Test Ticket");
        ticket.Description.Should().Be("This is a test ticket");
        ticket.Status.Should().Be(TicketStatus.New);
        ticket.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        ticket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_ValidCommand_SendsEmailNotification()
    {
        // Arrange
        var command = new CreateTicketCommand
        {
            Title = "Test Ticket",
            Description = "This is a test ticket"
        };

        // Act
        var ticketId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        _emailServiceMock.Verify(
            x => x.SendTicketCreatedNotificationAsync(ticketId, "Test Ticket"),
            Times.Once
        );
    }

    [Fact]
    public async Task Handle_ValidCommand_SetsStatusToNew()
    {
        // Arrange
        var command = new CreateTicketCommand
        {
            Title = "Another Test",
            Description = "Description"
        };

        // Act
        var ticketId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var ticket = await _context.Tickets.FindAsync(ticketId);
        ticket!.Status.Should().Be(TicketStatus.New);
    }
    [Fact]
    public async Task Handle_ValidCommand_CategorizesTicket()
    {
        // Arrange
        var command = new CreateTicketCommand
        {
            Title = "Printer Problem",
            Description = "It is broken"
        };

        _categorizationServiceMock.Setup(x => x.CategorizeTicketAsync(command.Title, command.Description))
            .ReturnsAsync("Hardware");

        // Act
        var ticketId = await _handler.Handle(command, CancellationToken.None);

        // Assert
        var ticket = await _context.Tickets.FindAsync(ticketId);
        ticket!.SuggestedCategory.Should().Be("Hardware");
        
        _categorizationServiceMock.Verify(x => x.CategorizeTicketAsync(command.Title, command.Description), Times.Once);
    }
}
