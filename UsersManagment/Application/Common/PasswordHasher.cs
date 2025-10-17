using System.Security.Cryptography;

namespace Application.Common;

public static class PasswordHasher
{
    private const int SaltSize = 16;       
    private const int SubkeySize = 32;     
    private const int Iterations = 100_000;
    public static string HashPassword(string password)
    {
        ArgumentNullException.ThrowIfNull(password);

        var salt = new byte[SaltSize];
        RandomNumberGenerator.Fill(salt);
        
        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256);
        var subkey = pbkdf2.GetBytes(SubkeySize);
        
        var hash = $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(subkey)}";
        
        return hash;
    }

    public static bool VerifyPassword(string password, string storedHash)
    {
        ArgumentNullException.ThrowIfNull(password);
        ArgumentNullException.ThrowIfNull(storedHash);

        var parts = storedHash.Split('.');

        if (parts.Length != 3)
        {
            return false;
        }

        if (!int.TryParse(parts[0], out var iterations))
        {
            return false;
        }
        var salt = Convert.FromBase64String(parts[1]);
        var expectedSubkey = Convert.FromBase64String(parts[2]);

        using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
        var actualSubkey = pbkdf2.GetBytes(expectedSubkey.Length);
        
        return CryptographicOperations.FixedTimeEquals(actualSubkey, expectedSubkey);
    }
}
