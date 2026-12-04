using ParkingLot.BusinessLogic.Interfaces;
using ParkingLot.DataAccess;
using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Services;

/// <summary>Прием оплаты за стоянку.</summary>
public class PaymentService
{
    private const int MinCardDigits = 13;
    private const int MaxCardDigits = 19;

    private readonly IPaymentGateway gateway;
    private readonly IReceiptPrinter printer;
    private readonly IBarrierController barrier;
    private readonly DebtService debtService;
    private readonly ParkingService parkingService;
    private readonly IPaymentRepository paymentRepository;
    private readonly ISessionRepository sessionRepository;
    private readonly DatabaseContext database;

    /// <summary>Создает сервис.</summary>
    /// <param name="gateway">Платежная система.</param>
    /// <param name="printer">Принтер чеков.</param>
    /// <param name="barrier">Шлагбаум.</param>
    /// <param name="debtService">Сервис задолженностей.</param>
    /// <param name="parkingService">Сервис стоянки.</param>
    /// <param name="paymentRepository">Репозиторий платежей.</param>
    /// <param name="sessionRepository">Репозиторий сессий.</param>
    /// <param name="database">Контекст базы данных.</param>
    public PaymentService(
        IPaymentGateway gateway,
        IReceiptPrinter printer,
        IBarrierController barrier,
        DebtService debtService,
        ParkingService parkingService,
        IPaymentRepository paymentRepository,
        ISessionRepository sessionRepository,
        DatabaseContext database)
    {
        this.gateway = gateway;
        this.printer = printer;
        this.barrier = barrier;
        this.debtService = debtService;
        this.parkingService = parkingService;
        this.paymentRepository = paymentRepository;
        this.sessionRepository = sessionRepository;
        this.database = database;
    }

    /// <summary>Принимает оплату банковской картой; при отказе банка блокирует выезд.</summary>
    /// <param name="payment">Платеж к оплате.</param>
    /// <param name="card">Номер карты.</param>
    /// <returns>Результат оплаты.</returns>
    public PaymentResult ProcessCardPayment(Payment payment, string card)
    {
        if (payment.Debt <= 0m)
        {
            return CompletePayment(payment, 0m, "Оплата не требуется.");
        }

        string digits = new string((card ?? string.Empty).Where(char.IsDigit).ToArray());
        if (digits.Length < MinCardDigits || digits.Length > MaxCardDigits)
        {
            throw new BusinessException("Номер карты введен неверно. Введите от 13 до 19 цифр без букв.");
        }

        PaymentResult bankResult = gateway.Charge(digits, payment.Debt);
        if (!bankResult.IsSuccess)
        {
            BlockForDebt(payment);
            return bankResult;
        }

        return CompletePayment(payment, payment.Debt, bankResult.TransactionId);
    }

    /// <summary>Принимает оплату наличными; при недостаточной сумме блокирует выезд.</summary>
    /// <param name="payment">Платеж к оплате.</param>
    /// <param name="amount">Внесенная сумма.</param>
    /// <returns>Результат оплаты.</returns>
    public PaymentResult AcceptCashPayment(Payment payment, decimal amount)
    {
        if (payment.Debt <= 0m)
        {
            return CompletePayment(payment, 0m, "Оплата не требуется.");
        }

        if (amount <= 0m)
        {
            throw new BusinessException("Введите внесенную сумму: она должна быть больше нуля.");
        }

        if (amount >= payment.Debt)
        {
            decimal change = amount - payment.Debt;
            PaymentResult paid = CompletePayment(payment, payment.Debt, "CASH");
            paid.Message = change > 0m ? $"Оплачено наличными. Сдача: {change:N2} руб." : "Оплачено наличными.";
            return paid;
        }

        payment.Prepayment += amount;
        BlockForDebt(payment);
        return new PaymentResult
        {
            IsSuccess = false,
            Message = $"Внесено {amount:N2} руб., остаток долга {payment.Debt:N2} руб. Выезд заблокирован."
        };
    }

    private PaymentResult CompletePayment(Payment payment, decimal amount, string transactionId)
    {
        database.RunInTransaction(() =>
        {
            payment.Prepayment += amount;
            payment.Debt = debtService.CalculateDebt(payment);
            payment.Status = PaymentStatus.Paid;
            payment.PaidAt = DateTime.Now;
            paymentRepository.Update(payment);
            parkingService.CloseSession(payment.SessionId);
        });

        printer.Print(payment);
        barrier.Open();
        return new PaymentResult { IsSuccess = true, TransactionId = transactionId, Message = "Оплата принята." };
    }

    private void BlockForDebt(Payment payment)
    {
        database.RunInTransaction(() =>
        {
            payment.Debt = debtService.CalculateDebt(payment);
            payment.Status = payment.Prepayment > 0m ? PaymentStatus.Partial : PaymentStatus.Debt;
            paymentRepository.Update(payment);
            ParkingSession session = sessionRepository.GetById(payment.SessionId)
                ?? throw new BusinessException("Сессия платежа не найдена.");
            debtService.BlockExit(session);
        });
    }
}
