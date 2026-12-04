namespace ParkingLot.Entities;

/// <summary>Вид скидки.</summary>
public enum DiscountKind
{
    /// <summary>Скидка по типу клиента (льготная категория).</summary>
    ByClientType = 0,

    /// <summary>Скидка по длительности стоянки.</summary>
    ByDuration = 1,

    /// <summary>Скидка по дисконтной карте постоянного клиента.</summary>
    DiscountCard = 2
}
