namespace ParkingLot.Entities;

/// <summary>Парковочное место.</summary>
public class ParkingPlace : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Номер места.</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Зона стоянки.</summary>
    public string Zone { get; set; } = string.Empty;

    /// <summary>Состояние места.</summary>
    public PlaceState State { get; set; } = PlaceState.Free;

    /// <summary>Проверяет, что место свободно.</summary>
    /// <returns>true, если место свободно.</returns>
    public bool IsFree()
    {
        return State == PlaceState.Free;
    }
}
