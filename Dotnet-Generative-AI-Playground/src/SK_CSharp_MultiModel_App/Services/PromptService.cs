using Microsoft.SemanticKernel;

namespace SK_CSharp_MultiModel_App.Services;

internal sealed class PromptService(Kernel kernel)
{
    public async Task<string> ExplainAsync(
        string question,
        string language = "English",
        string detailLevel = "practical and concise",
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(question))
        {
            throw new ArgumentException(
                "Question cannot be empty.", nameof(question));
        }
        var promptPath = Path.Combine(AppContext.BaseDirectory, "Prompts", "ExplainCode.prompt.txt");

        if (!File.Exists(promptPath))
        {
            throw new FileNotFoundException(
                $"Prompt template was not found: {promptPath}");
        }

        var promptTemplate = await File.ReadAllTextAsync(promptPath, cancellationToken);

        var arguments = new KernelArguments
        {
            ["question"] = question,
            ["language"] = language,
            ["detailLevel"] = detailLevel
        };

        var result = await kernel.InvokePromptAsync(promptTemplate, arguments, cancellationToken: cancellationToken);

        return Convert.ToString(result) ?? string.Empty;
    }
}
