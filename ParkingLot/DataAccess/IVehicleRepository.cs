using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным транспортных средств.</summary>
public interface IVehicleRepository : IRepository<Vehicle>
{
    /// <summary>Находит автомобиль по госномеру.</summary>
    /// <param name="plate">Госномер в нормализованном виде.</param>
    /// <returns>Автомобиль или null.</returns>
    Vehicle? FindByPlate(string plate);

    /// <summary>Возвращает автомобили владельца.</summary>
    /// <param name="ownerId">Идентификатор владельца.</param>
    /// <returns>Список автомобилей.</returns>
    List<Vehicle> GetByOwnerId(int ownerId);
}
