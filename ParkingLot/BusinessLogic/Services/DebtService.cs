using ParkingLot.BusinessLogic.Models;
using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Расчет задолженности и управление списком должников.</summary>
public class DebtService
{
    private readonly DatabaseContext context;
    private readonly IDebtorRepository debtorRepository;
    private readonly ISessionRepository sessionRepository;
    private readonly IPlaceRepository placeRepository;
    private readonly IPaymentRepository paymentRepository;
    private readonly IVehicleRepository vehicleRepository;

    /// <summary>Создает сервис.</summary>
    /// <param name="context">Контекст базы данных.</param>
    /// <param name="debtorRepository">Репозиторий должников.</param>
    /// <param name="sessionRepository">Репозиторий сессий.</param>
    /// <param name="placeRepository">Репозиторий мест.</param>
    /// <param name="paymentRepository">Репозиторий платежей.</param>
    /// <param name="vehicleRepository">Репозиторий автомобилей.</param>
    public DebtService(
        DatabaseContext context,
        IDebtorRepository debtorRepository,
        ISessionRepository sessionRepository,
        IPlaceRepository placeRepository,
        IPaymentRepository paymentRepository,
        IVehicleRepository vehicleRepository)
    {
        this.context = context;
        this.debtorRepository = debtorRepository;
        this.sessionRepository = sessionRepository;
        this.placeRepository = placeRepository;
        this.paymentRepository = paymentRepository;
        this.vehicleRepository = vehicleRepository;
    }

    /// <summary>Считает долг: накопленная стоимость минус предоплата и скидка, но не меньше нуля.</summary>
    /// <param name="payment">Платеж.</param>
    /// <returns>Сумма задолженности.</returns>
    public decimal CalculateDebt(Payment payment)
    {
        decimal debt = payment.AccruedCost - payment.Prepayment - payment.DiscountAmount;
        return Math.Max(0m, debt);
    }

    /// <summary>Блокирует выезд: сессия и место получают статус должника, создается запись о должнике.</summary>
    /// <param name="session">Сессия автомобиля.</param>
    public void BlockExit(ParkingSession session)
    {
        context.RunInTransaction(() =>
        {
            Payment payment = paymentRepository.GetBySessionId(session.Id)
                ?? throw new BusinessException("Для сессии не найден платеж, блокировка выезда невозможна.");
            session.Status = SessionStatus.Debtor;
            sessionRepository.Update(session);
            SetPlaceState(session.PlaceId, PlaceState.Debtor);
            RegisterDebtor(session.Id, payment.Debt);
        });
    }

    /// <summary>Возвращает действующий список должников.</summary>
    /// <returns>Строки списка с госномером и номером места.</returns>
    public List<DebtorInfo> GetDebtors()
    {
        List<DebtorInfo> result = new List<DebtorInfo>();
        foreach (DebtorRecord record in debtorRepository.GetActive())
        {
            ParkingSession? session = sessionRepository.GetById(record.SessionId);
            if (session == null)
            {
                continue;
            }

            Vehicle? vehicle = vehicleRepository.GetById(session.VehicleId);
            ParkingPlace? place = placeRepository.GetById(session.PlaceId);
            result.Add(new DebtorInfo
            {
                RecordId = record.Id,
                LicensePlate = vehicle?.LicensePlate ?? string.Empty,
                PlaceNumber = place?.Number ?? string.Empty,
                DebtAmount = record.DebtAmount,
                AddedAt = record.AddedAt
            });
        }

        return result;
    }

    /// <summary>Снимает должника с учета после погашения долга: платеж закрывается, сессия завершается, место освобождается.</summary>
    /// <param name="recordId">Идентификатор записи о должнике.</param>
    public void ReleaseDebtor(int recordId)
    {
        context.RunInTransaction(() =>
        {
            DebtorRecord record = debtorRepository.GetById(recordId)
                ?? throw new BusinessException("Запись о должнике не найдена. Обновите список.");
            if (!record.IsActive())
            {
                throw new BusinessException("Должник уже снят с учета. Обновите список.");
            }

            ParkingSession session = sessionRepository.GetById(record.SessionId)
                ?? throw new BusinessException("Сессия должника не найдена.");
            ClosePayment(session.Id);
            record.ReleasedAt = DateTime.Now;
            debtorRepository.Update(record);
            session.Status = SessionStatus.Completed;
            sessionRepository.Update(session);
            SetPlaceState(session.PlaceId, PlaceState.Free);
        });
    }

    private void ClosePayment(int sessionId)
    {
        Payment? payment = paymentRepository.GetBySessionId(sessionId);
        if (payment == null)
        {
            return;
        }

        payment.Prepayment = payment.AccruedCost - payment.DiscountAmount;
        payment.Debt = 0m;
        payment.Status = PaymentStatus.Paid;
        payment.PaidAt = DateTime.Now;
        paymentRepository.Update(payment);
    }

    private void RegisterDebtor(int sessionId, decimal debt)
    {
        DebtorRecord? existing = debtorRepository.FindActiveBySessionId(sessionId);
        if (existing != null)
        {
            existing.DebtAmount = debt;
            debtorRepository.Update(existing);
            return;
        }

        debtorRepository.Add(new DebtorRecord
        {
            SessionId = sessionId,
            DebtAmount = debt,
            AddedAt = DateTime.Now
        });
    }

    private void SetPlaceState(int placeId, PlaceState state)
    {
        ParkingPlace? place = placeRepository.GetById(placeId);
        if (place == null)
        {
            return;
        }

        place.State = state;
        placeRepository.Update(place);
    }
}
