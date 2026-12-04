using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Вход пользователей в АРМ.</summary>
public class AuthService
{
    private readonly IUserRepository userRepository;

    /// <summary>Создает сервис.</summary>
    /// <param name="userRepository">Репозиторий пользователей.</param>
    public AuthService(IUserRepository userRepository)
    {
        this.userRepository = userRepository;
    }

    /// <summary>Проверяет логин и пароль.</summary>
    /// <param name="login">Логин.</param>
    /// <param name="password">Пароль.</param>
    /// <returns>Оператор или управляющий.</returns>
    public User Login(string login, string password)
    {
        string trimmedLogin = (login ?? string.Empty).Trim();
        if (trimmedLogin.Length == 0 || string.IsNullOrEmpty(password))
        {
            throw new BusinessException("Введите логин и пароль.");
        }

        User? user = userRepository.FindByLogin(trimmedLogin);
        if (user == null || !user.CheckPassword(password))
        {
            throw new BusinessException("Неверный логин или пароль. Проверьте данные и повторите вход.");
        }

        return user;
    }
}
