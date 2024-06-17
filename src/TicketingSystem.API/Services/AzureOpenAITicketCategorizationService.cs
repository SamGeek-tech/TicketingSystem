using Microsoft.Extensions.Options;

namespace TicketingSystem.API.Services;

/// <summary>
/// Azure OpenAI categorization service
/// Suitable for enterprise production use with Azure
/// </summary>
public class AzureOpenAITicketCategorizationService : ITicketCategorizationService
{
    private readonly ILogger<AzureOpenAITicketCategorizationService> _logger;
    private readonly AiCategorizationOptions _options;
    private readonly FallbackCategorizationService _fallback;

    public AzureOpenAITicketCategorizationService(
        ILogger<AzureOpenAITicketCategorizationService> logger,
        IOptions<AiCategorizationOptions> options,
        FallbackCategorizationService fallback)
    {
        _logger = logger;
        _options = options.Value;
        _fallback = fallback;
    }

    public async Task<string> CategorizeTicketAsync(string title, string description)
    {
        if (string.IsNullOrWhiteSpace(_options.AzureOpenAIApiKey) || 
            string.IsNullOrWhiteSpace(_options.AzureOpenAIEndpoint))
        {
            _logger.LogWarning("Azure OpenAI not configured, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }

        try
        {
            _logger.LogInformation("Categorizing ticket with Azure OpenAI ({Deployment}): {Title}", 
                _options.AzureOpenAIDeploymentName ?? "gpt-4", title);

            // TODO: Implement Azure OpenAI API call
            // For now, use fallback
            // To implement:
            // 1. Add Azure.AI.OpenAI package
            // 2. Create OpenAIClient with endpoint and key
            // 3. Use ChatCompletions API with deployment name
            // 4. Validate and return category

            _logger.LogWarning("Azure OpenAI integration not yet implemented, using fallback");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Azure OpenAI API, falling back to keyword categorization");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
    }
}
