namespace TicketingSystem.API.Services;

public interface ITicketCategorizationService
{
    Task<string> CategorizeTicketAsync(string title, string description);
}

/// <summary>
/// Configuration for AI categorization providers
/// </summary>
public class AiCategorizationOptions
{
    public bool Enabled { get; set; }
    public string Provider { get; set; } = "Ollama"; // "Ollama", "Gemini", "OpenAI", "Azure"
    
    // Ollama settings
    public string? OllamaEndpoint { get; set; }
    public string? OllamaModelName { get; set; }
    
    // Gemini settings
    public string? GeminiApiKey { get; set; }
    
    // OpenAI settings
    public string? OpenAIApiKey { get; set; }
    public string? OpenAIModel { get; set; }
    
    // Azure OpenAI settings
    public string? AzureOpenAIEndpoint { get; set; }
    public string? AzureOpenAIApiKey { get; set; }
    public string? AzureOpenAIDeploymentName { get; set; }
}
