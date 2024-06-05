using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using TicketingSystem.API.Data;
using TicketingSystem.API.Features.Tickets.Commands;
using TicketingSystem.API.Models;
using TicketingSystem.Shared;

namespace TicketingSystem.Tests.Features.Tickets;

public class UpdateTicketStatusCommandHandlerTests
{
    private readonly TicketingDbContext _context;
    private readonly UpdateTicketStatusCommandHandler _handler;

    public UpdateTicketStatusCommandHandlerTests()
    {
        var options = new DbContextOptionsBuilder<TicketingDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new TicketingDbContext(options);
        _handler = new UpdateTicketStatusCommandHandler(_context);
    }

    [Fact]
    public async Task Handle_ValidTicketId_UpdatesStatusAndReturnsTrue()
    {
        // Arrange
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = "Test Ticket",
            Description = "Description",
            Status = TicketStatus.New,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var command = new UpdateTicketStatusCommand
        {
            TicketId = ticket.Id,
            NewStatus = TicketStatus.InProgress
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeTrue();
        
        var updatedTicket = await _context.Tickets.FindAsync(ticket.Id);
        updatedTicket!.Status.Should().Be(TicketStatus.InProgress);
        updatedTicket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public async Task Handle_InvalidTicketId_ReturnsFalse()
    {
        // Arrange
        var command = new UpdateTicketStatusCommand
        {
            TicketId = Guid.NewGuid(),
            NewStatus = TicketStatus.Resolved
        };

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task Handle_ValidTicketId_UpdatesUpdatedAtTimestamp()
    {
        // Arrange
        var originalTime = DateTime.UtcNow.AddHours(-1);
        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),
            Title = "Test Ticket",
            Description = "Description",
            Status = TicketStatus.New,
            CreatedAt = originalTime,
            UpdatedAt = originalTime
        };

        _context.Tickets.Add(ticket);
        await _context.SaveChangesAsync();

        var command = new UpdateTicketStatusCommand
        {
            TicketId = ticket.Id,
            NewStatus = TicketStatus.Closed
        };

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        var updatedTicket = await _context.Tickets.FindAsync(ticket.Id);
        updatedTicket!.UpdatedAt.Should().BeAfter(originalTime);
        updatedTicket.UpdatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }
}
