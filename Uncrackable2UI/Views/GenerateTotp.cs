using Spectre.Console;
using Uncrackable2.Services;

namespace Uncrackable2UI.Views;

public class GenerateTotp
{
	public static void Show()
	{
		AnsiConsole.MarkupLine("[bold]Generate TOTP[/]");

		string? secret = Utility.PromptOrCancel("Enter Base32 Secret:");
		if (secret == null) return;

		if (string.IsNullOrWhiteSpace(secret))
		{
			AnsiConsole.MarkupLine("[red]Secret is required![/]");
			Console.ReadKey(true);
			return;
		}

		string? timeStepInput = Utility.PromptOrCancel("Enter TimeStep (optional, default 30):");
		if (timeStepInput == null) return;

		int timeStep = 30;
		if (!string.IsNullOrWhiteSpace(timeStepInput) && int.TryParse(timeStepInput, out int t)) timeStep = t;

		string? digitsInput = Utility.PromptOrCancel("Enter Digits (optional, default 6):");
		if (digitsInput == null) return;

		int digits = 6;
		if (!string.IsNullOrWhiteSpace(digitsInput) && int.TryParse(digitsInput, out int d)) digits = d;

		AnsiConsole.MarkupLine("Using [blue]DateTime.UtcNow[/].");
		DateTime utcTime = DateTime.UtcNow;

		try
		{
			string totp = TotpService.GenerateTotp(secret, timeStep, digits, utcTime);
			AnsiConsole.MarkupLine($"Generated TOTP: [green]{totp}[/]");
		}
		catch (Exception ex)
		{
			AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
		}

		AnsiConsole.MarkupLine("Press any key to continue...");
		Console.ReadKey(true);
	}
}