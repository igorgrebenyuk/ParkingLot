namespace ParkingLot.Entities;

/// <summary>Тарифный план.</summary>
public class Tariff : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Название тарифа.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Цена за час.</summary>
    public decimal PricePerHour { get; set; }

    /// <summary>Цена за сутки.</summary>
    public decimal PricePerDay { get; set; }

    /// <summary>Порог перехода на суточный режим расчета, часов.</summary>
    public int DayThresholdHours { get; set; } = 24;

    /// <summary>Признак тарифа по умолчанию.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Определяет, нужно ли считать стоимость по суткам.</summary>
    /// <param name="duration">Длительность стоянки.</param>
    /// <returns>true, если длительность превышает порог.</returns>
    public bool IsDailyMode(TimeSpan duration)
    {
        return duration > TimeSpan.FromHours(DayThresholdHours);
    }
}
