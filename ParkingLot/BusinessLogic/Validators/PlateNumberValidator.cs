using System.Text.RegularExpressions;

namespace ParkingLot.BusinessLogic.Validators;

/// <summary>Проверка и нормализация государственного регистрационного знака.</summary>
public class PlateNumberValidator
{
    private const string AllowedLetters = "АВЕКМНОРСТУХ";
    private const string LatinLetters = "ABEKMHOPCTYX";

    private static readonly Regex PlatePattern = new Regex(
        $@"^[{AllowedLetters}][0-9]{{3}}[{AllowedLetters}]{{2}}[0-9]{{2,3}}\z",
        RegexOptions.CultureInvariant);

    /// <summary>Проверяет формат Х000ХХ000: буква, три цифры, две буквы, регион из 2–3 цифр.</summary>
    /// <param name="plate">Госномер в нормализованном виде.</param>
    /// <returns>true, если номер корректен.</returns>
    public bool IsValid(string? plate)
    {
        if (string.IsNullOrEmpty(plate))
        {
            return false;
        }

        return PlatePattern.IsMatch(plate);
    }

    /// <summary>Приводит введенный номер к единому виду: верхний регистр и русские буквы вместо латинских.</summary>
    /// <param name="plate">Введенный номер.</param>
    /// <returns>Нормализованный номер.</returns>
    public string Normalize(string? plate)
    {
        if (string.IsNullOrWhiteSpace(plate))
        {
            return string.Empty;
        }

        char[] characters = plate.Trim().Replace(" ", string.Empty).ToUpperInvariant().ToCharArray();
        for (int index = 0; index < characters.Length; index++)
        {
            int latinIndex = LatinLetters.IndexOf(characters[index]);
            if (latinIndex >= 0)
            {
                characters[index] = AllowedLetters[latinIndex];
            }
        }

        return new string(characters);
    }
}
