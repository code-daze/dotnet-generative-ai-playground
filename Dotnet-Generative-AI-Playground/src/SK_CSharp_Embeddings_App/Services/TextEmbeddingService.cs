using Microsoft.Extensions.AI;
using Microsoft.SemanticKernel.Connectors.Google;

namespace SK_CSharp_Embeddings_App.Services;

internal sealed class TextEmbeddingService
{
    private readonly IEmbeddingGenerator<string, Embedding<float>> _embeddingGenerator;
    public TextEmbeddingService()
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var modelId = "gemini-embedding-001";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            throw new InvalidOperationException(
                "Set the GEMINI_API_KEY environment variable.");
        }

        if (string.IsNullOrWhiteSpace(modelId))
        {
            throw new InvalidOperationException(
                "Set the GEMINI_EMBEDDING_MODEL environment variable.");
        }

        _embeddingGenerator = new GoogleAIEmbeddingGenerator(modelId: modelId, apiKey: apiKey, apiVersion: GoogleAIVersion.V1);
    }
    public async Task<ReadOnlyMemory<float>> GenerateAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            throw new ArgumentException(
                "Text to embed cannot be empty.", nameof(text));
        }

        var embeddings = await _embeddingGenerator.GenerateAsync(
            [text],
            cancellationToken: cancellationToken);

        return embeddings[0].Vector;
    }
}
