using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Models;

/// <summary>Результат регистрации въезда.</summary>
public class EntryResult
{
    /// <summary>Созданная сессия.</summary>
    public ParkingSession Session { get; set; } = new ParkingSession();

    /// <summary>Госномер автомобиля.</summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>Номер выданного парковочного места.</summary>
    public string PlaceNumber { get; set; } = string.Empty;
}
