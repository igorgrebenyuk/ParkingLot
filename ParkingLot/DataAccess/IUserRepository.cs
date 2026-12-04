using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным пользователей.</summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Находит пользователя по логину.</summary>
    /// <param name="login">Логин.</param>
    /// <returns>Пользователь или null.</returns>
    User? FindByLogin(string login);
}
