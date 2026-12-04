using ParkingLot.Entities;

namespace ParkingLot.DataAccess;

/// <summary>Доступ к данным о должниках.</summary>
public interface IDebtorRepository : IRepository<DebtorRecord>
{
    /// <summary>Возвращает действующие записи о должниках.</summary>
    /// <returns>Список записей, по которым долг не закрыт.</returns>
    List<DebtorRecord> GetActive();

    /// <summary>Находит действующую запись по сессии.</summary>
    /// <param name="sessionId">Идентификатор сессии.</param>
    /// <returns>Запись или null.</returns>
    DebtorRecord? FindActiveBySessionId(int sessionId);
}
