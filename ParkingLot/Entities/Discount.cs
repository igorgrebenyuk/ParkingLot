namespace ParkingLot.Entities;

/// <summary>Скидка.</summary>
public class Discount : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Название скидки.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Вид скидки.</summary>
    public DiscountKind Kind { get; set; }

    /// <summary>Размер скидки в процентах.</summary>
    public decimal Percent { get; set; }

    /// <summary>Фиксированная сумма скидки.</summary>
    public decimal FixedAmount { get; set; }

    /// <summary>Минимальная длительность в сутках для скидки по длительности.</summary>
    public int MinDays { get; set; }

    /// <summary>Льготная категория для скидки по типу клиента.</summary>
    public BenefitCategory Category { get; set; } = BenefitCategory.None;

    /// <summary>Вычисляет размер скидки от заданной суммы.</summary>
    /// <param name="baseAmount">Сумма, от которой считается скидка.</param>
    /// <returns>Процентная часть плюс фиксированная сумма.</returns>
    public decimal Calculate(decimal baseAmount)
    {
        return baseAmount * Percent / 100m + FixedAmount;
    }
}
