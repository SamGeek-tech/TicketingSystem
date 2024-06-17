using Microsoft.Extensions.Options;

namespace TicketingSystem.API.Services;

/// <summary>
/// Google Gemini AI categorization service
/// Suitable for production use with Google Cloud
/// </summary>
public class GeminiTicketCategorizationService : ITicketCategorizationService
{
    private readonly ILogger<GeminiTicketCategorizationService> _logger;
    private readonly AiCategorizationOptions _options;
    private readonly FallbackCategorizationService _fallback;

    public GeminiTicketCategorizationService(
        ILogger<GeminiTicketCategorizationService> logger,
        IOptions<AiCategorizationOptions> options,
        FallbackCategorizationService fallback)
    {
        _logger = logger;
        _options = options.Value;
        _fallback = fallback;
    }

    public async Task<string> CategorizeTicketAsync(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(_options.GeminiApiKey))
        {
            _logger.LogWarning("Gemini API key not configured, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }

        try
        {
            _logger.LogInformation("Categorizing ticket with Gemini AI: {Title}", title);

            // TODO: Implement Gemini API call
            // For now, use fallback
            // To implement:
            // 1. Add Google.GenerativeAI or Mscc.GenerativeAI package
            // 2. Create client with _options.GeminiApiKey
            // 3. Send prompt and get response
            // 4. Validate and return category

            _logger.LogWarning("Gemini integration not yet implemented, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Gemini API, falling back to keyword categorization");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
    }
}
