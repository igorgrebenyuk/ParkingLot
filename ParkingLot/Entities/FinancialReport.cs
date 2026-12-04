namespace ParkingLot.Entities;

/// <summary>Финансовый отчет за период.</summary>
public class FinancialReport
{
    /// <summary>Выручка: сумма полученных платежей.</summary>
    public decimal Revenue { get; set; }

    /// <summary>Ожидаемый доход от должников.</summary>
    public decimal ExpectedDebtIncome { get; set; }

    /// <summary>Сумма предоставленных скидок.</summary>
    public decimal DiscountsTotal { get; set; }
}
