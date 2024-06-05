using System.Net.Http.Json;
using TicketingSystem.Shared;

namespace TicketingSystem.Blazor.Services;

public class TicketApiClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<TicketApiClient> _logger;

    public TicketApiClient(HttpClient httpClient, ILogger<TicketApiClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;
    }

    public async Task<List<TicketDto>> GetTicketsAsync(TicketStatus? status = null)
    {
        try
        {
            var url = status.HasValue ? $"api/tickets?status={status.Value}" : "api/tickets";
            var tickets = await _httpClient.GetFromJsonAsync<List<TicketDto>>(url);
            return tickets ?? new List<TicketDto>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching tickets");
            return new List<TicketDto>();
        }
    }

    public async Task<TicketDto?> GetTicketByIdAsync(Guid id)
    {
        try
        {
            return await _httpClient.GetFromJsonAsync<TicketDto>($"api/tickets/{id}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching ticket {TicketId}", id);
            return null;
        }
    }

    public async Task<Guid?> CreateTicketAsync(CreateTicketRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/tickets", request);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Guid>();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating ticket");
            return null;
        }
    }

    public async Task<bool> UpdateTicketStatusAsync(Guid id, TicketStatus status)
    {
        try
        {
            var request = new UpdateTicketStatusRequest { Status = status };
            var response = await _httpClient.PutAsJsonAsync($"api/tickets/{id}/status", request);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating ticket status");
            return false;
        }
    }
}
