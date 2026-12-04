using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным платежей.</summary>
public interface IPaymentRepository : IRepository<Payment>
{
    /// <summary>Находит платеж по сессии.</summary>
    /// <param name="sessionId">Идентификатор сессии.</param>
    /// <returns>Платеж или null.</returns>
    Payment? GetBySessionId(int sessionId);

    /// <summary>Возвращает платежи, оплаченные в период.</summary>
    /// <param name="period">Период.</param>
    /// <returns>Список платежей.</returns>
    List<Payment> GetPaidInPeriod(DateRange period);

    /// <summary>Заменяет список скидок, примененных к платежу.</summary>
    /// <param name="paymentId">Идентификатор платежа.</param>
    /// <param name="discountIds">Идентификаторы примененных скидок.</param>
    void ReplaceDiscounts(int paymentId, IEnumerable<int> discountIds);
}
