using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.Connectors.Google;

namespace SK_CSharp_MultiModel_App;

internal static class KernelFactory
{
    public static Kernel CreateFromEnvironment()
    {
        var provider = Environment.GetEnvironmentVariable("AI_PROVIDER")
            ?? "Gemini";
        var builder = Kernel.CreateBuilder();
        switch (provider.Trim().ToLowerInvariant())
        {
            case "gemini":
                {
                    var apiKey = Required("GEMINI_API_KEY");
                    var model = "gemini-3.5-flash-lite";
                    builder.AddGoogleAIGeminiChatCompletion(modelId: model, apiKey: apiKey, apiVersion: GoogleAIVersion.V1);
                    break;
                }
            case "openrouter":
                {
                    var apiKey = Required("OPENROUTER_API_KEY")!;
                    var model = "perplexity/pplx-decider-flash-v1.3:free";
                    var endpoint = new Uri("https://api.groq.com/openai/v1");
                    builder.AddOpenAIChatCompletion(modelId: model, apiKey: apiKey, endpoint: endpoint);
                    break;
                }

            case "groq":
                {
                    var apiKey = Required("GROQ_API_KEY");
                    var model = "openai/gpt-oss-120b";
                    var endpoint = new Uri("https://api.groq.com/openai/v1");
                    builder.AddOpenAIChatCompletion(modelId: model, apiKey: apiKey, endpoint: endpoint);

                    break;
                }
            default:
                throw new InvalidOperationException(
                    $"Unsupported AI_PROVIDER '{provider}'. " +
                    "Choose Gemini, OpenRouter, or Groq.");
        }
        return builder.Build();

    }

    private static string Required(string variableName)
    {
        var value = Environment.GetEnvironmentVariable(variableName);
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidOperationException(
                $"Configuration error: {variableName} is not set.");
        }
        return value;
    }
}
