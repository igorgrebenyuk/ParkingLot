using System.Text.RegularExpressions;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Validators;

/// <summary>Проверка данных владельца.</summary>
public class OwnerValidator
{
    private const int MaxFullNameLength = 100;
    private const int MaxCardLength = 30;

    private static readonly Regex NamePattern = new Regex(@"^[\p{L}\s\.\-']+$");
    private static readonly Regex PhonePattern = new Regex(@"^\+?[0-9]{10,12}$");

    /// <summary>Проверяет данные владельца.</summary>
    /// <param name="owner">Проверяемый владелец.</param>
    /// <param name="error">Описание ошибки и порядок ее исправления.</param>
    /// <returns>true, если данные корректны.</returns>
    public bool Validate(Owner owner, out string error)
    {
        string fullName = owner.FullName.Trim();
        if (owner.IsRegular() && fullName.Length == 0)
        {
            error = "Для постоянного клиента необходимо указать ФИО. Заполните поле «ФИО» или выберите другой статус.";
            return false;
        }

        if (fullName.Length > MaxFullNameLength)
        {
            error = $"ФИО слишком длинное: допускается не более {MaxFullNameLength} символов.";
            return false;
        }

        if (fullName.Length > 0 && !NamePattern.IsMatch(fullName))
        {
            error = "ФИО может содержать только буквы, пробелы, точку и дефис. Уберите лишние символы.";
            return false;
        }

        if (!IsPhoneValid(owner.Phone))
        {
            error = "Телефон указан неверно. Введите от 10 до 12 цифр, например +79001234567.";
            return false;
        }

        if (owner.DiscountCardNumber.Trim().Length > MaxCardLength)
        {
            error = $"Номер дисконтной карты слишком длинный: допускается не более {MaxCardLength} символов.";
            return false;
        }

        error = string.Empty;
        return true;
    }

    private static bool IsPhoneValid(string phone)
    {
        string cleaned = Regex.Replace(phone, @"[\s\-\(\)]", string.Empty);
        if (cleaned.Length == 0)
        {
            return true;
        }

        return PhonePattern.IsMatch(cleaned);
    }
}
