using SK_CSharp_MultiModel_App.Services;

namespace SK_CSharp_MultiModel_App;

internal class GenAIConnector
{
    public static async Task Run()
    {
        try
        {
            var kernel = KernelFactory.CreateFromEnvironment();
            var promptService = new PromptService(kernel);

            Console.WriteLine("CodeDaze Enterprise AI Assistant");
            Console.WriteLine("Provider: " +
                (Environment.GetEnvironmentVariable("AI_PROVIDER") ?? "Gemini"));
            Console.WriteLine("Type a question, or 'exit' to quit.");

            while (true)
            {
                Console.Write("Type Your Question: ");
                var question = Console.ReadLine();

                Console.Write("Language [English]: ");
                var language = Console.ReadLine();
                language = string.IsNullOrWhiteSpace(language) ? "English" : language;

                Console.Write("Detail [practical and concise]: ");
                var detailLevel = Console.ReadLine();
                detailLevel = string.IsNullOrWhiteSpace(detailLevel)
                    ? "practical and concise"
                    : detailLevel;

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

                var answer = await promptService.ExplainAsync(question, language, detailLevel);

                Console.WriteLine("\n--- AI Response ---");
                Console.WriteLine(answer);

            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Application error: {ex.Message}");
            Environment.ExitCode = 1;
        }
    }
}
