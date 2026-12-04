namespace ParkingLot.BusinessLogic.Models;

/// <summary>Строка списка должников для АРМ Управляющего.</summary>
public class DebtorInfo
{
    /// <summary>Идентификатор записи о должнике.</summary>
    public int RecordId { get; set; }

    /// <summary>Госномер автомобиля.</summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>Номер парковочного места.</summary>
    public string PlaceNumber { get; set; } = string.Empty;

    /// <summary>Сумма долга.</summary>
    public decimal DebtAmount { get; set; }

    /// <summary>Время внесения в список должников.</summary>
    public DateTime AddedAt { get; set; }
}
