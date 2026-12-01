using Microsoft.SemanticKernel;

namespace SK_CSharp_Gemini_App;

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

        var builder = Kernel.CreateBuilder();
        builder.AddGoogleAIGeminiChatCompletion(modelId: model!, apiKey: apiKey!);

        var kernel = builder.Build();

        Console.WriteLine("My First C# AI Chat Assistant");
        Console.WriteLine("Microsoft Semantic Kernel + Google Gemini");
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


            var prompt = $"""
                            You are the Enterprise AI Engineering Assistant.
                            Help software engineers understand C#, .NET, APIs,
                            and software architecture.
                            Be clear and concise.
                            If you are uncertain, say so.
                            Do not claim to have accessed private systems or data.

                            User question:
                            {question}

                            Answer:
                            """;

            try
            {
                Console.WriteLine();
                Console.WriteLine("Assistant: thinking...");
                var response = await kernel.InvokePromptAsync(prompt);
                Console.WriteLine();
                Console.WriteLine($"Assistant: {Convert.ToString(response)}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error: {ex.Message}");
            }
        }


    }
}
