namespace ParkingLot.Entities;

/// <summary>Учетная запись пользователя АРМ.</summary>
public abstract class User : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Логин.</summary>
    public string Login { get; set; } = string.Empty;

    /// <summary>Хеш пароля.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>ФИО пользователя.</summary>
    public string FullName { get; set; } = string.Empty;

    /// <summary>Проверяет пароль пользователя.</summary>
    /// <param name="password">Введенный пароль.</param>
    /// <returns>true, если пароль верный.</returns>
    public bool CheckPassword(string password)
    {
        return PasswordHasher.Verify(password, PasswordHash);
    }
}
