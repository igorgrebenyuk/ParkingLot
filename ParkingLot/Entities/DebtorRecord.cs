namespace ParkingLot.Entities;

/// <summary>Запись о должнике: автомобиль с заблокированным выездом.</summary>
public class DebtorRecord : IEntity
{
    /// <inheritdoc />
    public int Id { get; set; }

    /// <summary>Идентификатор сессии.</summary>
    public int SessionId { get; set; }

    /// <summary>Сумма долга на момент блокировки.</summary>
    public decimal DebtAmount { get; set; }

    /// <summary>Время внесения в список.</summary>
    public DateTime AddedAt { get; set; }

    /// <summary>Время снятия с учета; null, пока долг не закрыт.</summary>
    public DateTime? ReleasedAt { get; set; }

    /// <summary>Проверяет, что запись действует.</summary>
    /// <returns>true, если долг еще не закрыт.</returns>
    public bool IsActive()
    {
        return !ReleasedAt.HasValue;
    }
}
