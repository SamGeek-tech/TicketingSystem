using Microsoft.Extensions.Options;

namespace TicketingSystem.API.Services;

/// <summary>
/// Factory that creates the appropriate AI categorization service based on configuration
/// </summary>
public class TicketCategorizationServiceFactory
{
    private readonly IServiceProvider _serviceProvider;
    private readonly AiCategorizationOptions _options;
    private readonly ILogger<TicketCategorizationServiceFactory> _logger;

    public TicketCategorizationServiceFactory(
        IServiceProvider serviceProvider,
        IOptions<AiCategorizationOptions> options,
        ILogger<TicketCategorizationServiceFactory> logger)
    {
        _serviceProvider = serviceProvider;
        _options = options.Value;
        _logger = logger;
    }

    public ITicketCategorizationService Create()
    {
        if (!_options.Enabled)
        {
            _logger.LogInformation("AI categorization is disabled, using fallback service");
            return _serviceProvider.GetRequiredService<FallbackCategorizationService>();
        }

        _logger.LogInformation("Creating AI categorization service for provider: {Provider}", _options.Provider);

        return _options.Provider?.ToLowerInvariant() switch
        {
            "ollama" => _serviceProvider.GetRequiredService<OllamaTicketCategorizationService>(),
            "gemini" => _serviceProvider.GetRequiredService<GeminiTicketCategorizationService>(),
            "openai" => _serviceProvider.GetRequiredService<OpenAITicketCategorizationService>(),
            "azure" or "azureopenai" => _serviceProvider.GetRequiredService<AzureOpenAITicketCategorizationService>(),
            _ => throw new InvalidOperationException($"Unknown AI provider: {_options.Provider}. Supported providers: Ollama, Gemini, OpenAI, Azure")
        };
    }
}
