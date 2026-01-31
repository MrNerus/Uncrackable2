using System.Security.Cryptography;

namespace Uncrackable2.Services;

public class TotpService
{
    public static string GenerateTotp(string base32Secret, int timeStep = 30, int digits = 6, DateTime? utcTime = null)
    {
        if (utcTime == null)
        {
            utcTime = DateTime.UtcNow;
        }

        byte[] key = CryptoService.Base32Decode(base32Secret);
        long unixTime = (long)(utcTime - new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc)).Value.TotalSeconds;

        long counter = unixTime / timeStep;
        byte[] counterBytes = BitConverter.GetBytes(counter);

        if (BitConverter.IsLittleEndian)
        {
            Array.Reverse(counterBytes);
        }

        using HMACSHA1 hmac = new HMACSHA1(key);
        byte[] hash = hmac.ComputeHash(counterBytes);

        int offset = hash[hash.Length - 1] & 0x0F;
        int binary = ((hash[offset] & 0x7F) << 24)
                     | ((hash[offset + 1] & 0xFF) << 16)
                     | ((hash[offset + 2] & 0xFF) << 8)
                     | (hash[offset + 3] & 0xFF);

        int otp = binary % (int)Math.Pow(10, digits);
        return otp.ToString().PadLeft(digits, '0');
    }

    public static bool ValidateTotp(string base32Secret, string totp, int timeStep = 30, int digits = 6,
        DateTime? utcTime = null, int allowedWindow = 1)
    {
        if (utcTime == null)
        {
            utcTime = DateTime.UtcNow;
        }

        for (int i = -allowedWindow; i <= allowedWindow; i++)
        {
            DateTime testTime = utcTime.Value.AddSeconds(i * timeStep);
            string generatedTotp = GenerateTotp(base32Secret, timeStep, digits, testTime);
            if (generatedTotp == totp)
            {
                return true;
            }
        }

        return false;
    }
}