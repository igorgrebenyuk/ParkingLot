using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным владельцев.</summary>
public interface IOwnerRepository : IRepository<Owner>
{
    /// <summary>Находит владельца автомобиля.</summary>
    /// <param name="vehicleId">Идентификатор автомобиля.</param>
    /// <returns>Владелец или null.</returns>
    Owner? FindByVehicleId(int vehicleId);
}
