using ParkingLot.BusinessLogic.Interfaces;
using ParkingLot.Entities;

namespace ParkingLot.Infrastructure;

/// <summary>Эмулятор банка: карта с номером, оканчивающимся на 0000, отклоняется.</summary>
public class BankGatewayStub : IPaymentGateway
{
    private const string DeclinedSuffix = "0000";

    /// <inheritdoc />
    public PaymentResult Charge(string card, decimal amount)
    {
        if (card.EndsWith(DeclinedSuffix, StringComparison.Ordinal))
        {
            return new PaymentResult
            {
                IsSuccess = false,
                Message = "Банк отклонил операцию: недостаточно средств на карте. Выезд заблокирован до погашения долга."
            };
        }

        return new PaymentResult
        {
            IsSuccess = true,
            TransactionId = Guid.NewGuid().ToString("N"),
            Message = "Операция одобрена."
        };
    }
}
