using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий парковочных мест.</summary>
public class PlaceRepository : RepositoryBase<ParkingPlace>, IPlaceRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public PlaceRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "ParkingPlaces";

    /// <inheritdoc />
    protected override string[] Columns => new[] { "Number", "Zone", "State" };

    /// <inheritdoc />
    public ParkingPlace? GetFreePlace()
    {
        return QuerySingle(SelectSql + " WHERE State = 0 ORDER BY Id LIMIT 1");
    }

    /// <inheritdoc />
    public ParkingPlace? GetByNumber(string number)
    {
        return QuerySingle(SelectSql + " WHERE Number = @number COLLATE NOCASE", ("@number", number));
    }

    /// <inheritdoc />
    protected override ParkingPlace Map(SqliteDataReader reader)
    {
        return new ParkingPlace
        {
            Id = reader.ReadInt(0),
            Number = reader.ReadText(1),
            Zone = reader.ReadText(2),
            State = reader.ReadEnum<PlaceState>(3)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(ParkingPlace entity)
    {
        return new object?[] { entity.Number, entity.Zone, entity.State };
    }
}
