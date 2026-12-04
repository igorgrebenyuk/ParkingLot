using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Формирование аналитических отчетов.</summary>
public class ReportService
{
    private const int HoursPerDay = 24;

    private readonly ISessionRepository sessionRepository;
    private readonly IPaymentRepository paymentRepository;
    private readonly IDebtorRepository debtorRepository;

    /// <summary>Создает сервис.</summary>
    /// <param name="sessionRepository">Репозиторий сессий.</param>
    /// <param name="paymentRepository">Репозиторий платежей.</param>
    /// <param name="debtorRepository">Репозиторий должников.</param>
    public ReportService(
        ISessionRepository sessionRepository,
        IPaymentRepository paymentRepository,
        IDebtorRepository debtorRepository)
    {
        this.sessionRepository = sessionRepository;
        this.paymentRepository = paymentRepository;
        this.debtorRepository = debtorRepository;
    }

    /// <summary>Строит финансовый отчет: выручка, ожидаемый доход от должников, скидки.</summary>
    /// <param name="period">Период отчета.</param>
    /// <returns>Финансовый отчет.</returns>
    public FinancialReport BuildFinancialReport(DateRange period)
    {
        List<Payment> paid = paymentRepository.GetPaidInPeriod(period);
        decimal expectedDebt = debtorRepository.GetActive()
            .Where(record => record.AddedAt < period.End)
            .Sum(record => record.DebtAmount);

        return new FinancialReport
        {
            Revenue = paid.Sum(payment => payment.Prepayment),
            DiscountsTotal = paid.Sum(payment => payment.DiscountAmount),
            ExpectedDebtIncome = expectedDebt
        };
    }

    /// <summary>Строит отчет по загруженности: пиковые часы и среднее время стоянки.</summary>
    /// <param name="period">Период отчета.</param>
    /// <returns>Отчет по загруженности.</returns>
    public OccupancyReport BuildOccupancyReport(DateRange period)
    {
        List<ParkingSession> sessions = sessionRepository.GetByPeriod(period);
        int[] load = new int[HoursPerDay];
        foreach (ParkingSession session in sessions)
        {
            AddSessionLoad(load, session, period);
        }

        return new OccupancyReport
        {
            PeakHours = FindPeakHours(load),
            AverageStay = CalculateAverageStay(sessions)
        };
    }

    private static void AddSessionLoad(int[] load, ParkingSession session, DateRange period)
    {
        DateTime from = session.EntryTime > period.Start ? session.EntryTime : period.Start;
        DateTime end = session.ExitTime ?? DateTime.Now;
        DateTime to = end < period.End ? end : period.End;
        DateTime slot = new DateTime(from.Year, from.Month, from.Day, from.Hour, 0, 0);
        while (slot < to)
        {
            load[slot.Hour]++;
            slot = slot.AddHours(1);
        }
    }

    private static List<int> FindPeakHours(int[] load)
    {
        int maxLoad = load.Max();
        if (maxLoad == 0)
        {
            return new List<int>();
        }

        List<int> peaks = new List<int>();
        for (int hour = 0; hour < load.Length; hour++)
        {
            if (load[hour] == maxLoad)
            {
                peaks.Add(hour);
            }
        }

        return peaks;
    }

    private static TimeSpan CalculateAverageStay(List<ParkingSession> sessions)
    {
        List<TimeSpan> stays = sessions
            .Where(session => session.ExitTime.HasValue)
            .Select(session => session.GetDuration())
            .ToList();
        if (stays.Count == 0)
        {
            return TimeSpan.Zero;
        }

        return TimeSpan.FromTicks((long)stays.Average(stay => stay.Ticks));
    }
}
