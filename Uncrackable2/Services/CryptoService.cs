using System.Security.Cryptography;
using System.Text;

namespace Uncrackable2.Services;

public class CryptoService
{
    public static byte[] Base32Decode(string input)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        input = input.TrimEnd('=').ToUpperInvariant();

        int byteCount = input.Length * 5 / 8;
        byte[] result = new byte[byteCount];

        int buffer = 0, bitsLeft = 0, index = 0;

        foreach (char c in input)
        {
            int val = alphabet.IndexOf(c);
            if (val < 0)
                throw new ArgumentException("Invalid Base32 character.");

            buffer = (buffer << 5) | val;
            bitsLeft += 5;

            if (bitsLeft >= 8)
            {
                result[index++] = (byte)(buffer >> (bitsLeft - 8));
                bitsLeft -= 8;
            }
        }

        return result;
    }

    public static string Base32Encode(byte[] bytes)
    {
        const string alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
        int byteCount = bytes.Length;
        int bitCount = byteCount * 8;
        int padding = (bitCount + 4) / 5 * 5 - bitCount;
        int outputLength = (bitCount + 4) / 5 * 8;
        char[] result = new char[outputLength];

        int buffer = 0, bitsLeft = 0, index = 0;

        foreach (byte b in bytes)
        {
            buffer = (buffer << 8) | b;
            bitsLeft += 8;

            while (bitsLeft >= 5)
            {
                result[index++] = alphabet[(buffer >> (bitsLeft - 5)) & 0x1F];
                bitsLeft -= 5;
            }
        }

        for (int i = 0; i < padding; i++)
        {
            result[index++] = '=';
        }

        return new string(result);
    }

    public static string GenerateSecretKey(int length = 20)
    {
        byte[] randomBytes = new byte[length];
        using RandomNumberGenerator rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomBytes);
        return Base32Encode(randomBytes);
    }

    public static string AesEncrypt(string plainText, string password)
    {
        if (string.IsNullOrEmpty(plainText)) return plainText;
        if (string.IsNullOrEmpty(password)) throw new ArgumentNullException(nameof(password));

        byte[] salt = new byte[16]; // In real app, store salt with data. For simplicity here, we might use fixed salt or prepend. 
        // Let's prepend salt to result to be stateless.
        using (var rng = RandomNumberGenerator.Create())
        {
            rng.GetBytes(salt);
        }

        using var aes = Aes.Create();
        // Derive Key and IV from password and salt
        // user Pbkdf2 static method as constructor is obsolete
        
        // Note: calling Pbkdf2 twice with same parameters produces same output if we don't vary something.
        // Standard practice with Pbkdf2 is to generate enough bytes for both or vary salt/context?
        // Actually, if I call it individually, I get deterministic output for (password, salt). 
        // If I want distinct Key and IV, I should generate 48 bytes and split them.
        
        byte[] keyIv = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 48);
        byte[] finalKey = new byte[32];
        byte[] finalIv = new byte[16];
        Array.Copy(keyIv, 0, finalKey, 0, 32);
        Array.Copy(keyIv, 32, finalIv, 0, 16);

        aes.Key = finalKey;
        aes.IV = finalIv;

        using var encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream();
        ms.Write(salt, 0, salt.Length); // Prepend salt
        using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
        using (var sw = new StreamWriter(cs))
        {
            sw.Write(plainText);
        }

        return Convert.ToBase64String(ms.ToArray());
    }

    public static string AesDecrypt(string encryptedText, string password)
    {
        if (string.IsNullOrEmpty(encryptedText)) return encryptedText;
        if (string.IsNullOrEmpty(password)) throw new ArgumentNullException(nameof(password));

        byte[] fullCipher = Convert.FromBase64String(encryptedText);
        
        // Extract salt
        byte[] salt = new byte[16];
        if (fullCipher.Length < 16) throw new ArgumentException("Invalid encrypted data");
        Array.Copy(fullCipher, 0, salt, 0, 16);

        using var aes = Aes.Create();
        
        byte[] keyIv = Rfc2898DeriveBytes.Pbkdf2(password, salt, 100000, HashAlgorithmName.SHA256, 48);
        byte[] finalKey = new byte[32];
        byte[] finalIv = new byte[16];
        Array.Copy(keyIv, 0, finalKey, 0, 32);
        Array.Copy(keyIv, 32, finalIv, 0, 16);
        
        aes.Key = finalKey;
        aes.IV = finalIv;

        using var decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
        using var ms = new MemoryStream(fullCipher, 16, fullCipher.Length - 16);
        using var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
        using var sr = new StreamReader(cs);
        
        return sr.ReadToEnd();
    }

    public static string DeriveKey(string key, string salt)
    {
        byte[] saltBytes = Encoding.UTF8.GetBytes(salt);
        using (var sha = SHA256.Create())
        {
            saltBytes = sha.ComputeHash(saltBytes);
        }

        byte[] finalKeyBytes = Rfc2898DeriveBytes.Pbkdf2(
            Encoding.UTF8.GetBytes(key),
            saltBytes,
            100_000,
            HashAlgorithmName.SHA256,
            32
        );

        return Convert.ToBase64String(finalKeyBytes);
    }
}