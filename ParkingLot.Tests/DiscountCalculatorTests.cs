using ParkingLot.BusinessLogic.Calculators;
using ParkingLot.Entities;
using Xunit;

namespace ParkingLot.Tests;

/// <summary>Тесты расчета скидок.</summary>
public class DiscountCalculatorTests
{
    private readonly DiscountCalculator calculator = new DiscountCalculator();

    private static List<Discount> CreateDiscounts()
    {
        return new List<Discount>
        {
            new Discount { Kind = DiscountKind.ByClientType, Percent = 20m, Category = BenefitCategory.Pensioner },
            new Discount { Kind = DiscountKind.ByDuration, Percent = 10m, MinDays = 5 },
            new Discount { Kind = DiscountKind.DiscountCard, Percent = 5m }
        };
    }

    /// <summary>Скидка по длительности действует с 5 суток включительно.</summary>
    [Theory]
    [InlineData(4, 0)]
    [InlineData(5, 100)]
    public void DurationDiscount_Boundary(int days, int expected)
    {
        decimal discount = calculator.CalculateDiscount(1000m, null, days, CreateDiscounts());

        Assert.Equal(expected, discount);
    }

    /// <summary>Скидка по карте действует только на постоянных клиентов.</summary>
    [Fact]
    public void CardDiscount_OnlyForRegular()
    {
        Owner oneTime = new Owner { Status = ClientStatus.OneTime, DiscountCardNumber = "123" };
        Owner regular = new Owner { Status = ClientStatus.Regular, DiscountCardNumber = "123" };

        Assert.Equal(0m, calculator.CalculateDiscount(1000m, oneTime, 1, CreateDiscounts()));
        Assert.Equal(50m, calculator.CalculateDiscount(1000m, regular, 1, CreateDiscounts()));
    }

    /// <summary>Сумма скидок не может превысить стоимость, итог никогда не отрицательный.</summary>
    [Fact]
    public void OverlappingDiscounts_NeverExceedCost()
    {
        List<Discount> discounts = new List<Discount>
        {
            new Discount { Kind = DiscountKind.ByDuration, Percent = 70m, MinDays = 1 },
            new Discount { Kind = DiscountKind.DiscountCard, Percent = 70m },
            new Discount { Kind = DiscountKind.ByDuration, FixedAmount = 5000m, MinDays = 1 }
        };
        Owner regular = new Owner { Status = ClientStatus.Regular, DiscountCardNumber = "123" };

        decimal discount = calculator.CalculateDiscount(1000m, regular, 1, discounts);

        Assert.Equal(1000m, discount);
    }
}
