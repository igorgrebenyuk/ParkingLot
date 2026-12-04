namespace ParkingLot.Entities;

/// <summary>Состояние парковочного места.</summary>
public enum PlaceState
{
    /// <summary>Место свободно.</summary>
    Free = 0,

    /// <summary>Место занято.</summary>
    Occupied = 1,

    /// <summary>На месте автомобиль-должник.</summary>
    Debtor = 2
}
