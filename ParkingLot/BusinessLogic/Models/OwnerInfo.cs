using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Models;

/// <summary>Владелец вместе со списком его автомобилей.</summary>
public class OwnerInfo
{
    /// <summary>Владелец.</summary>
    public Owner Owner { get; set; } = new Owner();

    /// <summary>Госномера автомобилей владельца через запятую.</summary>
    public string Plates { get; set; } = string.Empty;

    /// <summary>Название индивидуального тарифа или пустая строка.</summary>
    public string TariffName { get; set; } = string.Empty;
}
