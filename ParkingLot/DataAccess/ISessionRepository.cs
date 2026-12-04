using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным парковочных сессий.</summary>
public interface ISessionRepository : IRepository<ParkingSession>
{
    /// <summary>Находит незавершенную сессию автомобиля.</summary>
    /// <param name="plate">Госномер в нормализованном виде.</param>
    /// <returns>Сессия или null.</returns>
    ParkingSession? FindActiveByPlate(string plate);

    /// <summary>Находит незавершенную сессию на месте.</summary>
    /// <param name="placeId">Идентификатор места.</param>
    /// <returns>Сессия или null.</returns>
    ParkingSession? FindActiveByPlaceId(int placeId);

    /// <summary>Возвращает все незавершенные сессии.</summary>
    /// <returns>Список сессий автомобилей на стоянке.</returns>
    List<ParkingSession> GetOnLot();

    /// <summary>Возвращает сессии, пересекающиеся с периодом.</summary>
    /// <param name="period">Период.</param>
    /// <returns>Список сессий.</returns>
    List<ParkingSession> GetByPeriod(DateRange period);
}
