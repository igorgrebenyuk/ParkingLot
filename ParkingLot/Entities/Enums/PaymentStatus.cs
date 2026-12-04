namespace ParkingLot.Entities;

/// <summary>Статус оплаты.</summary>
public enum PaymentStatus
{
    /// <summary>Оплачено полностью.</summary>
    Paid = 0,

    /// <summary>Оплачено частично.</summary>
    Partial = 1,

    /// <summary>Есть задолженность.</summary>
    Debt = 2
}
