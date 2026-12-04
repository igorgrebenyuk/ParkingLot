using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным тарифов.</summary>
public interface ITariffRepository : IRepository<Tariff>
{
    /// <summary>Возвращает тариф по умолчанию.</summary>
    /// <returns>Тариф или null, если он не задан.</returns>
    Tariff? GetDefault();
}
