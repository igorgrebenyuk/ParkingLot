using ParkingLot.BusinessLogic.Calculators;
using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Формирование счета за стоянку.</summary>
public class BillingService
{
    private readonly TariffCalculator tariffCalculator;
    private readonly DiscountCalculator discountCalculator;
    private readonly DebtService debtService;
    private readonly ITariffRepository tariffRepository;
    private readonly IOwnerRepository ownerRepository;
    private readonly IDiscountRepository discountRepository;
    private readonly IPaymentRepository paymentRepository;
    private readonly ISessionRepository sessionRepository;

    /// <summary>Создает сервис.</summary>
    /// <param name="tariffCalculator">Калькулятор тарифа.</param>
    /// <param name="discountCalculator">Калькулятор скидок.</param>
    /// <param name="debtService">Сервис задолженностей.</param>
    /// <param name="tariffRepository">Репозиторий тарифов.</param>
    /// <param name="ownerRepository">Репозиторий владельцев.</param>
    /// <param name="discountRepository">Репозиторий скидок.</param>
    /// <param name="paymentRepository">Репозиторий платежей.</param>
    /// <param name="sessionRepository">Репозиторий сессий.</param>
    public BillingService(
        TariffCalculator tariffCalculator,
        DiscountCalculator discountCalculator,
        DebtService debtService,
        ITariffRepository tariffRepository,
        IOwnerRepository ownerRepository,
        IDiscountRepository discountRepository,
        IPaymentRepository paymentRepository,
        ISessionRepository sessionRepository)
    {
        this.tariffCalculator = tariffCalculator;
        this.discountCalculator = discountCalculator;
        this.debtService = debtService;
        this.tariffRepository = tariffRepository;
        this.ownerRepository = ownerRepository;
        this.discountRepository = discountRepository;
        this.paymentRepository = paymentRepository;
        this.sessionRepository = sessionRepository;
    }

    /// <summary>Рассчитывает платеж по сессии с зафиксированным временем выезда и переводит сессию в состояние ожидания оплаты.</summary>
    /// <param name="session">Сессия.</param>
    /// <returns>Сохраненный платеж.</returns>
    public Payment CalculateBill(ParkingSession session)
    {
        if (!session.ExitTime.HasValue)
        {
            throw new BusinessException("Для расчета необходимо зафиксировать время выезда.");
        }

        Tariff tariff = tariffRepository.GetById(session.TariffId)
            ?? throw new BusinessException("Тариф сессии не найден в базе данных.");
        Owner? owner = ownerRepository.FindByVehicleId(session.VehicleId);
        TimeSpan duration = session.GetDuration();
        int days = (int)duration.TotalDays;
        List<Discount> allDiscounts = discountRepository.GetAll();
        List<Discount> applied = discountCalculator.GetApplicable(owner, days, allDiscounts);
        decimal accrued = tariffCalculator.CalculateCost(duration, tariff);

        Payment payment = paymentRepository.GetBySessionId(session.Id) ?? new Payment { SessionId = session.Id };
        payment.BaseCost = tariffCalculator.GetUnitPrice(duration, tariff);
        payment.AccruedCost = accrued;
        payment.DiscountAmount = discountCalculator.CalculateDiscount(accrued, owner, days, allDiscounts);
        payment.Debt = debtService.CalculateDebt(payment);
        payment.Status = DetermineStatus(payment);
        SavePayment(payment, applied);

        session.Status = SessionStatus.AwaitingPayment;
        sessionRepository.Update(session);
        return payment;
    }

    private static PaymentStatus DetermineStatus(Payment payment)
    {
        if (payment.Debt <= 0m)
        {
            return PaymentStatus.Paid;
        }

        return payment.Prepayment > 0m ? PaymentStatus.Partial : PaymentStatus.Debt;
    }

    private void SavePayment(Payment payment, List<Discount> applied)
    {
        if (payment.Id == 0)
        {
            paymentRepository.Add(payment);
        }
        else
        {
            paymentRepository.Update(payment);
        }

        paymentRepository.ReplaceDiscounts(payment.Id, applied.Select(discount => discount.Id));
    }
}
