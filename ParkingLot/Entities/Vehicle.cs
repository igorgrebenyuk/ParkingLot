namespace ParkingLot.Entities;

/// <summary>Транспортное средство.</summary>
public class Vehicle : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Государственный регистрационный знак (уникальный).</summary>
    public string LicensePlate { get; set; } = string.Empty;

    /// <summary>Марка и модель.</summary>
    public string BrandModel { get; set; } = string.Empty;

    /// <summary>Цвет.</summary>
    public string Color { get; set; } = string.Empty;

    /// <summary>Владелец; null для разового клиента без записи в базе.</summary>
    public int? OwnerId { get; set; }

    /// <summary>Проверяет, что у автомобиля есть владелец.</summary>
    /// <returns>true, если владелец указан.</returns>
    public bool HasOwner()
    {
        return OwnerId.HasValue;
    }
}
