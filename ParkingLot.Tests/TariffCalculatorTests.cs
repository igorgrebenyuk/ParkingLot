using ParkingLot.BusinessLogic.Calculators;
using ParkingLot.Entities;
using Xunit;

namespace ParkingLot.Tests;

/// <summary>Тесты расчета стоимости стоянки.</summary>
public class TariffCalculatorTests
{
    private readonly TariffCalculator calculator = new TariffCalculator();

    private static Tariff CreateTariff()
    {
        return new Tariff { PricePerHour = 100m, PricePerDay = 800m, DayThresholdHours = 24 };
    }

    /// <summary>Въезд в 23:30 и выезд в 01:30 следующих суток — это 2 часа, а не отрицательное время.</summary>
    [Fact]
    public void Duration_AcrossMidnight_IsTwoHours()
    {
        DateTime entry = new DateTime(2026, 11, 28, 23, 30, 0);
        DateTime exit = new DateTime(2026, 11, 29, 1, 30, 0);

        Assert.Equal(2, calculator.RoundUpToHours(exit - entry));
        Assert.Equal(200m, calculator.CalculateCost(exit - entry, CreateTariff()));
    }

    /// <summary>Неполный час округляется вверх, минимум — один час.</summary>
    [Theory]
    [InlineData(1, 1)]
    [InlineData(60, 1)]
    [InlineData(61, 2)]
    [InlineData(119, 2)]
    public void RoundUp_PartialHour_GoesUp(int minutes, int expectedHours)
    {
        Assert.Equal(expectedHours, calculator.RoundUpToHours(TimeSpan.FromMinutes(minutes)));
    }

    /// <summary>Ровно 24 часа тарифицируются почасово, больше 24 часов — посуточно.</summary>
    [Fact]
    public void DailyMode_StartsAfterThreshold()
    {
        Tariff tariff = CreateTariff();

        Assert.Equal(2400m, calculator.CalculateCost(TimeSpan.FromHours(24), tariff));
        Assert.Equal(1600m, calculator.CalculateCost(TimeSpan.FromHours(25), tariff));
        Assert.Equal(2400m, calculator.CalculateCost(TimeSpan.FromHours(49), tariff));
    }
}
