using System.Security.Cryptography;

namespace ParkingLot.Entities;

/// <summary>Хеширование и проверка паролей пользователей.</summary>
public static class PasswordHasher
{
    private const int SaltSize = 16;
    private const int HashSize = 32;
    private const int Iterations = 100000;

    /// <summary>Создает хеш пароля со случайной солью.</summary>
    /// <param name="password">Пароль в открытом виде.</param>
    /// <returns>Строка вида «соль:хеш» в формате Base64.</returns>
    public static string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Derive(password, salt);
        return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
    }

    /// <summary>Проверяет пароль по сохраненному хешу.</summary>
    /// <param name="password">Введенный пароль.</param>
    /// <param name="stored">Хеш из базы данных.</param>
    /// <returns>true, если пароль верный.</returns>
    public static bool Verify(string password, string stored)
    {
        string[] parts = stored.Split(':');
        if (parts.Length != 2)
        {
            return false;
        }

        byte[] salt = Convert.FromBase64String(parts[0]);
        byte[] expected = Convert.FromBase64String(parts[1]);
        byte[] actual = Derive(password, salt);
        return CryptographicOperations.FixedTimeEquals(expected, actual);
    }

    private static byte[] Derive(string password, byte[] salt)
    {
        return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
    }
}
