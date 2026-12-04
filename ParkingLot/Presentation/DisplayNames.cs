using ParkingLot.Entities;

namespace ParkingLot.Presentation;

/// <summary>Русские названия значений перечислений для отображения пользователю.</summary>
public static class DisplayNames
{
    /// <summary>Название статуса клиента.</summary>
    /// <param name="status">Статус клиента.</param>
    /// <returns>Текст для интерфейса.</returns>
    public static string ClientStatusText(ClientStatus status)
    {
        switch (status)
        {
            case ClientStatus.Regular:
                return "Постоянный";
            case ClientStatus.Corporate:
                return "Корпоративный";
            default:
                return "Разовый";
        }
    }

    /// <summary>Название льготной категории.</summary>
    /// <param name="category">Льготная категория.</param>
    /// <returns>Текст для интерфейса.</returns>
    public static string BenefitText(BenefitCategory category)
    {
        switch (category)
        {
            case BenefitCategory.Pensioner:
                return "Пенсионер";
            case BenefitCategory.Disabled:
                return "Инвалид";
            default:
                return "Нет";
        }
    }

    /// <summary>Форматирует длительность стоянки.</summary>
    /// <param name="duration">Длительность.</param>
    /// <returns>Текст вида «5 ч 30 мин».</returns>
    public static string DurationText(TimeSpan duration)
    {
        int hours = (int)duration.TotalHours;
        return $"{hours} ч {duration.Minutes} мин";
    }

    /// <summary>Форматирует денежную сумму.</summary>
    /// <param name="amount">Сумма.</param>
    /// <returns>Текст вида «1 200,00 руб.».</returns>
    public static string MoneyText(decimal amount)
    {
        return $"{amount:N2} руб.";
    }
}
