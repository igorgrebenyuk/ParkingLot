using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий парковочных сессий.</summary>
public class SessionRepository : RepositoryBase<ParkingSession>, ISessionRepository
{
    private const int CompletedStatus = (int)SessionStatus.Completed;

    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public SessionRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "ParkingSessions";

    /// <inheritdoc />
    protected override string[] Columns => new[]
    {
        "VehicleId", "PlaceId", "TariffId", "OperatorId", "EntryTime", "ExitTime", "Status"
    };

    /// <inheritdoc />
    public ParkingSession? FindActiveByPlate(string plate)
    {
        string sql = SelectSql
            + $" WHERE Status <> {CompletedStatus}"
            + " AND VehicleId IN (SELECT Id FROM Vehicles WHERE LicensePlate = @plate)";
        return QuerySingle(sql, ("@plate", plate));
    }

    /// <inheritdoc />
    public ParkingSession? FindActiveByPlaceId(int placeId)
    {
        string sql = SelectSql + $" WHERE Status <> {CompletedStatus} AND PlaceId = @placeId";
        return QuerySingle(sql, ("@placeId", placeId));
    }

    /// <inheritdoc />
    public List<ParkingSession> GetOnLot()
    {
        return Query(SelectSql + $" WHERE Status <> {CompletedStatus} ORDER BY Id");
    }

    /// <inheritdoc />
    public List<ParkingSession> GetByPeriod(DateRange period)
    {
        string sql = SelectSql + " WHERE EntryTime < @end AND (ExitTime IS NULL OR ExitTime >= @start) ORDER BY Id";
        return Query(sql, ("@start", period.Start), ("@end", period.End));
    }

    /// <inheritdoc />
    protected override ParkingSession Map(SqliteDataReader reader)
    {
        return new ParkingSession
        {
            Id = reader.ReadInt(0),
            VehicleId = reader.ReadInt(1),
            PlaceId = reader.ReadInt(2),
            TariffId = reader.ReadInt(3),
            OperatorId = reader.ReadInt(4),
            EntryTime = reader.ReadTime(5),
            ExitTime = reader.ReadNullableTime(6),
            Status = reader.ReadEnum<SessionStatus>(7)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(ParkingSession entity)
    {
        return new object?[]
        {
            entity.VehicleId, entity.PlaceId, entity.TariffId, entity.OperatorId,
            entity.EntryTime, entity.ExitTime, entity.Status
        };
    }
}
