using SK_CSharp_Embeddings_App.Embeddings;
using SK_CSharp_Embeddings_App.Services;

namespace SK_CSharp_Embeddings_App;

internal class GenAIConnector
{
    public static async Task Run()
    {
        try
        {
            var embeddingService = new TextEmbeddingService();

            var examples = new[]
            {
                "The API returns HTTP 500 when the database connection fails.",
                "The service responds with an internal server error when it cannot connect to the database.",
                "The team scheduled a review of the office holiday calendar."
            };
            var vectors = new List<ReadOnlyMemory<float>>();

            foreach (var text in examples)
            {
                var vector = await embeddingService.GenerateAsync(text);
                vectors.Add(vector);

                Console.WriteLine();
                Console.WriteLine($"Text: {text}");
                Console.WriteLine($"Dimensions: {vector.Length}");
                Console.WriteLine(
                    "First five values: " +
                    string.Join(", ", vector.Span[..Math.Min(5, vector.Length)]
                        .ToArray()
                        .Select(value => value.ToString("F4"))));
            }

            var firstVsSecond = CosineSimilarity.Calculate(vectors[0].Span, vectors[1].Span);

            var firstVsThird = CosineSimilarity.Calculate(vectors[0].Span, vectors[2].Span);

            Console.WriteLine();
            Console.WriteLine($"API/database error vs paraphrase: {firstVsSecond:F4}");
            Console.WriteLine($"API/database error vs holiday calendar: {firstVsThird:F4}");

            Console.ReadKey();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Embedding demo failed: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
