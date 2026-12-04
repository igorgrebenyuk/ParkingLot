using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Models;

/// <summary>Парковочное место с госномером стоящего на нем автомобиля.</summary>
public class PlaceInfo
{
    /// <summary>Парковочное место.</summary>
    public ParkingPlace Place { get; set; } = new ParkingPlace();

    /// <summary>Госномер автомобиля; пусто, если место свободно.</summary>
    public string LicensePlate { get; set; } = string.Empty;
}
