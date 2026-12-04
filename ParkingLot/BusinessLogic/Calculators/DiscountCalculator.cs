using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Calculators;

/// <summary>Расчет скидок.</summary>
public class DiscountCalculator
{
    /// <summary>Выбирает скидки, применимые к клиенту и длительности стоянки.</summary>
    /// <param name="owner">Владелец или null для разового клиента без записи.</param>
    /// <param name="days">Количество полных суток стоянки.</param>
    /// <param name="discounts">Все доступные скидки.</param>
    /// <returns>Применимые скидки.</returns>
    public List<Discount> GetApplicable(Owner? owner, int days, IEnumerable<Discount> discounts)
    {
        return discounts.Where(discount => IsApplicable(discount, owner, days)).ToList();
    }

    /// <summary>Суммирует применимые скидки: проценты не более 100 %, затем фиксированные суммы.</summary>
    /// <param name="cost">Стоимость до скидки.</param>
    /// <param name="owner">Владелец или null.</param>
    /// <param name="days">Количество полных суток стоянки.</param>
    /// <param name="discounts">Все доступные скидки.</param>
    /// <returns>Скидка в рублях, не превышающая стоимость.</returns>
    public decimal CalculateDiscount(decimal cost, Owner? owner, int days, IEnumerable<Discount> discounts)
    {
        List<Discount> applicable = GetApplicable(owner, days, discounts);
        decimal percent = Math.Min(100m, applicable.Sum(discount => discount.Percent));
        decimal fixedPart = applicable.Sum(discount => discount.FixedAmount);
        decimal total = cost * percent / 100m + fixedPart;
        return LimitToCost(Math.Round(total, 2, MidpointRounding.AwayFromZero), cost);
    }

    private static decimal LimitToCost(decimal discount, decimal cost)
    {
        return Math.Max(0m, Math.Min(discount, cost));
    }

    private static bool IsApplicable(Discount discount, Owner? owner, int days)
    {
        switch (discount.Kind)
        {
            case DiscountKind.ByClientType:
                return owner != null
                    && owner.BenefitCategory != BenefitCategory.None
                    && discount.Category == owner.BenefitCategory;
            case DiscountKind.ByDuration:
                return days >= discount.MinDays;
            case DiscountKind.DiscountCard:
                return owner != null
                    && owner.IsRegular()
                    && !string.IsNullOrWhiteSpace(owner.DiscountCardNumber);
            default:
                return false;
        }
    }
}
