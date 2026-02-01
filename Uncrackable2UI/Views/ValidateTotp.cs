using Spectre.Console;
using Uncrackable2.Services;

namespace Uncrackable2UI.Views;

public class ValidateTotp
{
	public static void Show()
	{
		AnsiConsole.MarkupLine("[bold]Validate TOTP[/]");

		string? secret = Utility.PromptOrCancel("Enter Base32 Secret:");
		if (secret == null) return;

		if (string.IsNullOrWhiteSpace(secret))
		{
			AnsiConsole.MarkupLine("[red]Secret is required![/]");
			Console.ReadKey(true);
			return;
		}

		string? totp = Utility.PromptOrCancel("Enter TOTP:");
		if (totp == null) return;

		if (string.IsNullOrWhiteSpace(totp))
		{
			AnsiConsole.MarkupLine("[red]TOTP is required![/]");
			Console.ReadKey(true);
			return;
		}

		// Defaults
		int timeStep = 30;
		int digits = 6;
		DateTime utcTime = DateTime.UtcNow;

		try
		{
			bool isValid = TotpService.ValidateTotp(secret, totp, timeStep, digits, utcTime);
			if (isValid)
				AnsiConsole.MarkupLine("Result: [green]Valid[/]");
			else
				AnsiConsole.MarkupLine("Result: [red]Invalid[/]");
		}
		catch (Exception ex)
		{
			AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
		}

		AnsiConsole.MarkupLine("Press any key to continue...");
		Console.ReadKey(true);
	}
}