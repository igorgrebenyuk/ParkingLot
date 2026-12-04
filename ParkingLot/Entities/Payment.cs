namespace ParkingLot.Entities;

/// <summary>Платеж по парковочной сессии.</summary>
public class Payment : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Идентификатор сессии.</summary>
    public int SessionId { get; set; }

    /// <summary>Цена расчетной единицы (час или сутки), примененная при расчете.</summary>
    public decimal BaseCost { get; set; }

    /// <summary>Накопленная стоимость сессии до скидки.</summary>
    public decimal AccruedCost { get; set; }

    /// <summary>Примененная скидка в денежном выражении.</summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>Внесенная предоплата.</summary>
    public decimal Prepayment { get; set; }

    /// <summary>Текущая задолженность.</summary>
    public decimal Debt { get; set; }

    /// <summary>Статус оплаты.</summary>
    public PaymentStatus Status { get; set; } = PaymentStatus.Debt;

    /// <summary>Время успешной оплаты.</summary>
    public DateTime? PaidAt { get; set; }

    /// <summary>Проверяет, что платеж оплачен полностью.</summary>
    /// <returns>true, если задолженности нет.</returns>
    public bool IsFullyPaid()
    {
        return Debt <= 0;
    }
}
