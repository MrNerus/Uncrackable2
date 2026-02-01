using Spectre.Console;

namespace Uncrackable2UI.Views;

public class Utility
{
    /// <summary>
    /// Prompts the user for input. Returns null if the user cancels (types 'c' or 'exit').
    /// Returns empty string if the user presses Enter (meaning "default" or "empty").
    /// </summary>
    public static string? PromptOrCancel(string promptText)
    {
        var input = AnsiConsole.Prompt(
            new TextPrompt<string>(promptText + " [grey](type 'c' to cancel)[/]")
                .AllowEmpty());

        if (input.Equals("c", StringComparison.OrdinalIgnoreCase) ||
            input.Equals("exit", StringComparison.OrdinalIgnoreCase))
        {
            return null; // Cancelled
        }

        return input;
    }
}