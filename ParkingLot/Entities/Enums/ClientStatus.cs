namespace ParkingLot.Entities;

/// <summary>Статус клиента автостоянки.</summary>
public enum ClientStatus
{
    /// <summary>Постоянный клиент.</summary>
    Regular = 0,

    /// <summary>Разовый клиент.</summary>
    OneTime = 1,

    /// <summary>Корпоративный клиент.</summary>
    Corporate = 2
}
