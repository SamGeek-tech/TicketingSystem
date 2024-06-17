using Microsoft.Extensions.Options;

namespace TicketingSystem.API.Services;

/// <summary>
/// OpenAI categorization service
/// Suitable for production use with OpenAI API
/// </summary>
public class OpenAITicketCategorizationService : ITicketCategorizationService
{
    private readonly ILogger<OpenAITicketCategorizationService> _logger;
    private readonly AiCategorizationOptions _options;
    private readonly FallbackCategorizationService _fallback;

    public OpenAITicketCategorizationService(
        ILogger<OpenAITicketCategorizationService> logger,
        IOptions<AiCategorizationOptions> options,
        FallbackCategorizationService fallback)
    {
        _logger = logger;
        _options = options.Value;
        _fallback = fallback;
    }

    public async Task<string> CategorizeTicketAsync(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(_options.OpenAIApiKey))
        {
            _logger.LogWarning("OpenAI API key not configured, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }

        try
        {
            _logger.LogInformation("Categorizing ticket with OpenAI ({Model}): {Title}", 
                _options.OpenAIModel ?? "gpt-4o-mini", title);

            // TODO: Implement OpenAI API call
            // For now, use fallback
            // To implement:
            // 1. Add OpenAI or Azure.AI.OpenAI package
            // 2. Create client with _options.OpenAIApiKey
            // 3. Use ChatCompletions API
            // 4. Validate and return category

            _logger.LogWarning("OpenAI integration not yet implemented, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling OpenAI API, falling back to keyword categorization");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
    }
}
