using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий записей о должниках.</summary>
public class DebtorRepository : RepositoryBase<DebtorRecord>, IDebtorRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public DebtorRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "DebtorRecords";

    /// <inheritdoc />
    protected override string[] Columns => new[] { "SessionId", "DebtAmount", "AddedAt", "ReleasedAt" };

    /// <inheritdoc />
    public List<DebtorRecord> GetActive()
    {
        return Query(SelectSql + " WHERE ReleasedAt IS NULL ORDER BY AddedAt");
    }

    /// <inheritdoc />
    public DebtorRecord? FindActiveBySessionId(int sessionId)
    {
        string sql = SelectSql + " WHERE ReleasedAt IS NULL AND SessionId = @sessionId";
        return QuerySingle(sql, ("@sessionId", sessionId));
    }

    /// <inheritdoc />
    protected override DebtorRecord Map(SqliteDataReader reader)
    {
        return new DebtorRecord
        {
            Id = reader.ReadInt(0),
            SessionId = reader.ReadInt(1),
            DebtAmount = reader.ReadMoney(2),
            AddedAt = reader.ReadTime(3),
            ReleasedAt = reader.ReadNullableTime(4)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(DebtorRecord entity)
    {
        return new object?[] { entity.SessionId, entity.DebtAmount, entity.AddedAt, entity.ReleasedAt };
    }
}
