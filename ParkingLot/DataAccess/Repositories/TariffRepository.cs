using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий тарифов.</summary>
public class TariffRepository : RepositoryBase<Tariff>, ITariffRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public TariffRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Tariffs";

    /// <inheritdoc />
    protected override string[] Columns => new[]
    {
        "Name", "PricePerHour", "PricePerDay", "DayThresholdHours", "IsDefault"
    };

    /// <inheritdoc />
    public Tariff? GetDefault()
    {
        return QuerySingle(SelectSql + " WHERE IsDefault = 1 ORDER BY Id LIMIT 1");
    }

    /// <inheritdoc />
    protected override Tariff Map(SqliteDataReader reader)
    {
        return new Tariff
        {
            Id = reader.ReadInt(0),
            Name = reader.ReadText(1),
            PricePerHour = reader.ReadMoney(2),
            PricePerDay = reader.ReadMoney(3),
            DayThresholdHours = reader.ReadInt(4),
            IsDefault = reader.ReadFlag(5)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(Tariff entity)
    {
        return new object?[]
        {
            entity.Name, entity.PricePerHour, entity.PricePerDay, entity.DayThresholdHours, entity.IsDefault
        };
    }
}
