using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Interfaces;

/// <summary>Принтер фискальных чеков.</summary>
public interface IReceiptPrinter
{
    /// <summary>Печатает чек по платежу.</summary>
    /// <param name="payment">Оплаченный платеж.</param>
    void Print(Payment payment);
}
