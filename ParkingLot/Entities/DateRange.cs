namespace ParkingLot.Entities;

/// <summary>Период времени для отчетов: начало включается, конец не включается.</summary>
/// <param name="Start">Начало периода.</param>
/// <param name="End">Конец периода.</param>
public record DateRange(DateTime Start, DateTime End);
