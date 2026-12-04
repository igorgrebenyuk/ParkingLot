using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Calculators;

/// <summary>Расчет стоимости стоянки по тарифу.</summary>
public class TariffCalculator
{
    private const int HoursPerDay = 24;

    /// <summary>Возвращает цену расчетной единицы: сутки при превышении порога, иначе час.</summary>
    /// <param name="duration">Длительность стоянки.</param>
    /// <param name="tariff">Тариф.</param>
    /// <returns>Цена за час или за сутки.</returns>
    public decimal GetUnitPrice(TimeSpan duration, Tariff tariff)
    {
        if (tariff.IsDailyMode(duration))
        {
            return tariff.PricePerDay;
        }

        return tariff.PricePerHour;
    }

    /// <summary>Рассчитывает стоимость стоянки.</summary>
    /// <param name="duration">Длительность стоянки.</param>
    /// <param name="tariff">Тариф.</param>
    /// <returns>Стоимость до применения скидок.</returns>
    public decimal CalculateCost(TimeSpan duration, Tariff tariff)
    {
        int hours = RoundUpToHours(duration);
        if (tariff.IsDailyMode(duration))
        {
            int days = (hours + HoursPerDay - 1) / HoursPerDay;
            return days * tariff.PricePerDay;
        }

        return hours * tariff.PricePerHour;
    }

    /// <summary>Округляет длительность вверх до полного часа; минимум один час.</summary>
    /// <param name="duration">Длительность стоянки.</param>
    /// <returns>Количество оплачиваемых часов.</returns>
    public int RoundUpToHours(TimeSpan duration)
    {
        long ticks = duration.Ticks;
        long hours = (ticks + TimeSpan.TicksPerHour - 1) / TimeSpan.TicksPerHour;
        if (hours < 1)
        {
            hours = 1;
        }

        return (int)hours;
    }
}
