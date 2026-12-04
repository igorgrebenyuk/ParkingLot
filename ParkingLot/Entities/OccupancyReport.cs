namespace ParkingLot.Entities;

/// <summary>Отчет по загруженности стоянки за период.</summary>
public class OccupancyReport
{
    /// <summary>Часы суток с наибольшей загрузкой.</summary>
    public List<int> PeakHours { get; set; } = new List<int>();

    /// <summary>Среднее время нахождения автомобиля на стоянке.</summary>
    public TimeSpan AverageStay { get; set; }
}
