namespace ParkingLot.Entities;

/// <summary>Парковочная сессия: время от въезда до выезда автомобиля.</summary>
public class ParkingSession : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Идентификатор автомобиля.</summary>
    public int VehicleId { get; set; }

    /// <summary>Идентификатор парковочного места.</summary>
    public int PlaceId { get; set; }

    /// <summary>Идентификатор примененного тарифа.</summary>
    public int TariffId { get; set; }

    /// <summary>Идентификатор оператора, зарегистрировавшего въезд.</summary>
    public int OperatorId { get; set; }

    /// <summary>Время въезда.</summary>
    public DateTime EntryTime { get; set; }

    /// <summary>Время выезда; null, пока автомобиль на стоянке.</summary>
    public DateTime? ExitTime { get; set; }

    /// <summary>Состояние сессии.</summary>
    public SessionStatus Status { get; set; } = SessionStatus.Active;

    /// <summary>Вычисляет длительность стоянки по полным значениям даты и времени.</summary>
    /// <returns>Время от въезда до выезда или до текущего момента.</returns>
    public TimeSpan GetDuration()
    {
        DateTime end = ExitTime ?? DateTime.Now;
        return end - EntryTime;
    }

    /// <summary>Проверяет, что автомобиль еще находится на стоянке.</summary>
    /// <returns>true, если сессия не завершена.</returns>
    public bool IsActive()
    {
        return Status != SessionStatus.Completed;
    }
}
