using Google.GenAI;

namespace First_CSharp_AI_App;

internal class GoogleGenAI
{
    public static async Task Run()
    {
        var apiKey = Environment.GetEnvironmentVariable("GEMINI_API_KEY");
        var model = Environment.GetEnvironmentVariable("GEMINI_MODEL");

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            Console.Error.WriteLine(
                "Configuration error: GEMINI_API_KEY is not set.");
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            Console.Error.WriteLine(
                "Configuration error: GEMINI_MODEL is not set.");
        }

        var client = new Client(apiKey: apiKey);

        Console.WriteLine("My First C# AI Engineering Assistant");
        Console.WriteLine("Type 'exit' to quit.");
        Console.WriteLine();
        while (true)
        {
            Console.Write("Type Your Question: ");
            var question = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(question))
            {
                Console.WriteLine("Please enter a valid question.");
                continue;
            }

            if (question.ToLower() == "exit")
            {
                break;
            }

            if (question.Length > 4_000)
            {
                Console.WriteLine(
                    "Question is too long. Please keep it under 4,000 characters.");
                continue;
            }


            try
            {
                Console.WriteLine("Assistant: thinking...");
                var response = await client.Models.GenerateContentAsync(
                    model: model!,
                    contents: question);

                var answer = response.Candidates?
                    .FirstOrDefault()?
                    .Content?
                    .Parts?
                    .FirstOrDefault()?
                    .Text;

                Console.WriteLine();

                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.WriteLine(
                        "The model returned no text. Try rephrasing the question.");
                }
                else
                {
                    Console.WriteLine($"Assistant: {answer}");
                }

            }
            catch (OperationCanceledException)
            {
                Console.WriteLine();
                Console.WriteLine("Request cancelled.");
                break;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine();
                Console.Error.WriteLine(
                    $"Gemini request failed ({ex.GetType().Name}).");
                Console.Error.WriteLine(
                    "Check your key, model availability, quota, network, and local diagnostics.");
                Console.Error.WriteLine();
            }
        }

    }
}
