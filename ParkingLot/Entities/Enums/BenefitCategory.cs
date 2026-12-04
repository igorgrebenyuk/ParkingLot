namespace ParkingLot.Entities;

/// <summary>Льготная категория клиента.</summary>
public enum BenefitCategory
{
    /// <summary>Льготы нет.</summary>
    None = 0,

    /// <summary>Пенсионер.</summary>
    Pensioner = 1,

    /// <summary>Инвалид.</summary>
    Disabled = 2
}
