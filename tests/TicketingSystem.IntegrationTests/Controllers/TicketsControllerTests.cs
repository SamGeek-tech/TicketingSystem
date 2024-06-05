using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TicketingSystem.API.Data;
using TicketingSystem.Shared;

namespace TicketingSystem.IntegrationTests.Controllers;

public class TicketsControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public TicketsControllerTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                // Remove the existing DbContext registration
                services.RemoveAll(typeof(DbContextOptions<TicketingDbContext>));
                
                // Add in-memory database for testing
                services.AddDbContext<TicketingDbContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDatabase_" + Guid.NewGuid());
                });
            });
        });
    }

    [Fact]
    public async Task CreateTicket_ValidRequest_ReturnsCreatedWithTicketId()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateTicketRequest
        {
            Title = "Integration Test Ticket",
            Description = "This is an integration test"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
        
        var ticketId = await response.Content.ReadFromJsonAsync<Guid>();
        ticketId.Should().NotBeEmpty();
    }

    [Fact]
    public async Task CreateTicket_ValidRequest_SavesTicketToDatabase()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateTicketRequest
        {
            Title = "Database Test Ticket",
            Description = "Testing database persistence"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets", request);
        var ticketId = await response.Content.ReadFromJsonAsync<Guid>();

        // Assert - Verify ticket exists in database
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();
        
        var ticket = await context.Tickets.FindAsync(ticketId);
        ticket.Should().NotBeNull();
        ticket!.Title.Should().Be("Database Test Ticket");
        ticket.Description.Should().Be("Testing database persistence");
        ticket.Status.Should().Be(TicketStatus.New);
    }

    [Fact]
    public async Task GetTicketById_ExistingTicket_ReturnsTicket()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Create a ticket first
        var createRequest = new CreateTicketRequest
        {
            Title = "Get Test Ticket",
            Description = "Testing GET endpoint"
        };
        var createResponse = await client.PostAsJsonAsync("/api/tickets", createRequest);
        var ticketId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        // Act
        var response = await client.GetAsync($"/api/tickets/{ticketId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        
        var ticket = await response.Content.ReadFromJsonAsync<TicketDto>();
        ticket.Should().NotBeNull();
        ticket!.Id.Should().Be(ticketId);
        ticket.Title.Should().Be("Get Test Ticket");
    }

    [Fact]
    public async Task GetTicketById_NonExistentTicket_ReturnsNotFound()
    {
        // Arrange
        var client = _factory.CreateClient();
        var nonExistentId = Guid.NewGuid();

        // Act
        var response = await client.GetAsync($"/api/tickets/{nonExistentId}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateTicketStatus_ValidRequest_ReturnsNoContent()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Create a ticket first
        var createRequest = new CreateTicketRequest
        {
            Title = "Update Test Ticket",
            Description = "Testing status update"
        };
        var createResponse = await client.PostAsJsonAsync("/api/tickets", createRequest);
        var ticketId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var updateRequest = new UpdateTicketStatusRequest
        {
            Status = TicketStatus.InProgress
        };

        // Act
        var response = await client.PutAsJsonAsync($"/api/tickets/{ticketId}/status", updateRequest);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task UpdateTicketStatus_ValidRequest_UpdatesDatabase()
    {
        // Arrange
        var client = _factory.CreateClient();
        
        // Create a ticket first
        var createRequest = new CreateTicketRequest
        {
            Title = "Status Update Test",
            Description = "Testing database update"
        };
        var createResponse = await client.PostAsJsonAsync("/api/tickets", createRequest);
        var ticketId = await createResponse.Content.ReadFromJsonAsync<Guid>();

        var updateRequest = new UpdateTicketStatusRequest
        {
            Status = TicketStatus.Resolved
        };

        // Act
        await client.PutAsJsonAsync($"/api/tickets/{ticketId}/status", updateRequest);

        // Assert - Verify status was updated in database
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();
        
        var ticket = await context.Tickets.FindAsync(ticketId);
        ticket!.Status.Should().Be(TicketStatus.Resolved);
    }
    [Fact]
    public async Task CreateTicket_WithHardwareKeywords_AssignsHardwareCategory()
    {
        // Arrange
        var client = _factory.CreateClient();
        var request = new CreateTicketRequest
        {
            Title = "Printer Issue",
            Description = "The printer is not working"
        };

        // Act
        var response = await client.PostAsJsonAsync("/api/tickets", request);
        var ticketId = await response.Content.ReadFromJsonAsync<Guid>();

        // Assert
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<TicketingDbContext>();
        
        var ticket = await context.Tickets.FindAsync(ticketId);
        ticket.Should().NotBeNull();
        ticket!.SuggestedCategory.Should().Be("Hardware");
    }
}
