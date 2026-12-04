namespace ParkingLot.Entities;

/// <summary>Результат попытки оплаты.</summary>
public class PaymentResult
{
    /// <summary>Признак успешной оплаты.</summary>
    public bool IsSuccess { get; set; }

    /// <summary>Идентификатор транзакции банка.</summary>
    public string TransactionId { get; set; } = string.Empty;

    /// <summary>Сообщение для пользователя.</summary>
    public string Message { get; set; } = string.Empty;
}
