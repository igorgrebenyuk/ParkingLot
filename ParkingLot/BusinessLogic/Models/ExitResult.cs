using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Models;

/// <summary>Результат регистрации выезда и расчета стоимости.</summary>
public class ExitResult
{
    /// <summary>Сессия, по которой выполнен расчет.</summary>
    public ParkingSession Session { get; set; } = new ParkingSession();

    /// <summary>Платеж с рассчитанными суммами.</summary>
    public Payment Payment { get; set; } = new Payment();

    /// <summary>Госномер автомобиля.</summary>
    public string LicensePlate { get; set; } = string.Empty;
}
