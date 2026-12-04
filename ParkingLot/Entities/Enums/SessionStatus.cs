namespace ParkingLot.Entities;

/// <summary>Состояние парковочной сессии (диаграмма переходов состояний).</summary>
public enum SessionStatus
{
    /// <summary>Автомобиль на стоянке.</summary>
    Active = 0,

    /// <summary>Зафиксирован выезд, выполняется расчет.</summary>
    Calculation = 1,

    /// <summary>Расчет выполнен, ожидается оплата.</summary>
    AwaitingPayment = 2,

    /// <summary>Автомобиль-должник, выезд заблокирован.</summary>
    Debtor = 3,

    /// <summary>Сессия завершена.</summary>
    Completed = 4
}
