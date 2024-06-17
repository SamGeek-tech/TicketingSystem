using Microsoft.Extensions.Options;
using OllamaSharp;
using OllamaSharp.Models;
using System.Text;

namespace TicketingSystem.API.Services;

public class OllamaTicketCategorizationService : ITicketCategorizationService
{
    private readonly ILogger<OllamaTicketCategorizationService> _logger;
    private readonly AiCategorizationOptions _options;
    private readonly FallbackCategorizationService _fallback;
    private readonly string _ollamaEndpoint;
    private readonly string _modelName;

    public OllamaTicketCategorizationService(
        ILogger<OllamaTicketCategorizationService> logger,
        IOptions<AiCategorizationOptions> options,
        FallbackCategorizationService fallback)
    {
        _logger = logger;
        _options = options.Value;
        _fallback = fallback;
        _ollamaEndpoint = _options.OllamaEndpoint ?? "http://localhost:11434";
        _modelName = _options.OllamaModelName ?? "llama3.2";
    }

    public async Task<string> CategorizeTicketAsync(string title, string description)
    {
        try
        {
            _logger.LogInformation("Categorizing ticket with Ollama AI ({Model}): {Title}", _modelName, title);

            var ollama = new OllamaApiClient(new Uri(_ollamaEndpoint));
            
            // Check if model is available
            try
            {
                var models = await ollama.ListLocalModels();
                var modelExists = models?.Any(m => m.Name.Contains(_modelName, StringComparison.OrdinalIgnoreCase)) ?? false;
                
                if (!modelExists)
                {
                    _logger.LogWarning("Ollama model '{ModelName}' not found locally. Using fallback.", _modelName);
                    return await _fallback.CategorizeTicketAsync(title, description);
                }
            }
            catch
            {
                _logger.LogWarning("Could not list Ollama models, proceeding anyway");
            }

            var prompt = $@"You are a support ticket categorization system. Analyze the following ticket and return ONLY the category name from this list:
- Hardware
- Software
- Network
- Access/Auth
- Billing
- General

Ticket Title: {title}
Ticket Description: {description}

Return only the category name, nothing else. No explanations, just the category.";

            var responseBuilder = new StringBuilder();
            
            await foreach (var stream in ollama.Generate(new GenerateRequest { Model = _modelName, Prompt = prompt }))
            {
                if (!string.IsNullOrEmpty(stream?.Response))
                {
                    responseBuilder.Append(stream.Response);
                }
            }
            
            var category = responseBuilder.ToString().Trim();
            
            // Validate the category is one of our expected values
            var validCategories = new[] { "Hardware", "Software", "Network", "Access/Auth", "Billing", "General" };
            if (!validCategories.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                _logger.LogWarning("Ollama returned unexpected category '{Category}', using fallback", category);
                return await _fallback.CategorizeTicketAsync(title, description);
            }

            _logger.LogInformation("Ollama AI categorized ticket as: {Category}", category);
            return category;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "Cannot connect to Ollama server at {Endpoint}. Is Ollama running? Falling back to keyword categorization.", _ollamaEndpoint);
            return await _fallback.CategorizeTicketAsync(title, description);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error calling Ollama API, falling back to keyword-based categorization");
            return await _fallback.CategorizeTicketAsync(title, description);
        }
    }
}
