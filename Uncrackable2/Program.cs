using Uncrackable2.Services;


Console.WriteLine("Choose Option:");
Console.WriteLine("1. Generate Secret Key");
Console.WriteLine("2. Generate TOTP");
Console.WriteLine("3. Validate TOTP");
Console.WriteLine("4. Exit");

string option = Console.ReadLine() ?? throw new InvalidOperationException("No option selected");

switch (option)
{
    case "1":
        Console.WriteLine("Enter length:");
        int.TryParse(Console.ReadLine(), out int length);
        Console.WriteLine(CryptoService.GenerateSecretKey(length));
        break;
    case "2":
        Console.WriteLine("Enter Base32 Secret:");
        string base32Secret = Console.ReadLine() ?? throw new InvalidOperationException("No Base32 secret entered");
        Console.WriteLine(TotpService.GenerateTotp(base32Secret));
        break;
    case "3":
        Console.WriteLine("Enter Base32 Secret:");
        string base32Secret2 = Console.ReadLine() ?? throw new InvalidOperationException("No Base32 secret entered");
        Console.WriteLine("Enter TOTP:");
        string totp = Console.ReadLine() ?? throw new InvalidOperationException("No TOTP entered");
        Console.WriteLine(TotpService.ValidateTotp(base32Secret2, totp));
        break;
    case "4":
        break;
    default:
        Console.WriteLine("Invalid option.");
        break;
}