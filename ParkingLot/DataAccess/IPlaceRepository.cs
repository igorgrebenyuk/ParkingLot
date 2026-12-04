using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным парковочных мест.</summary>
public interface IPlaceRepository : IRepository<ParkingPlace>
{
    /// <summary>Возвращает первое свободное место.</summary>
    /// <returns>Свободное место или null, если мест нет.</returns>
    ParkingPlace? GetFreePlace();

    /// <summary>Находит место по номеру.</summary>
    /// <param name="number">Номер места.</param>
    /// <returns>Место или null.</returns>
    ParkingPlace? GetByNumber(string number);
}
