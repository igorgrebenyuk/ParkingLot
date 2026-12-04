using ParkingLot.Entities;

namespace ParkingLot.BusinessLogic.Interfaces;

/// <summary>Платежная система (банк).</summary>
public interface IPaymentGateway
{
    /// <summary>Списывает сумму с банковской карты.</summary>
    /// <param name="card">Номер карты.</param>
    /// <param name="amount">Сумма списания.</param>
    /// <returns>Результат операции.</returns>
    PaymentResult Charge(string card, decimal amount);
}
