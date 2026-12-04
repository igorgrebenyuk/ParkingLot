using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий транспортных средств.</summary>
public class VehicleRepository : RepositoryBase<Vehicle>, IVehicleRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public VehicleRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Vehicles";

    /// <inheritdoc />
    protected override string[] Columns => new[] { "LicensePlate", "BrandModel", "Color", "OwnerId" };

    /// <inheritdoc />
    public Vehicle? FindByPlate(string plate)
    {
        return QuerySingle(SelectSql + " WHERE LicensePlate = @plate", ("@plate", plate));
    }

    /// <inheritdoc />
    public List<Vehicle> GetByOwnerId(int ownerId)
    {
        return Query(SelectSql + " WHERE OwnerId = @ownerId ORDER BY Id", ("@ownerId", ownerId));
    }

    /// <inheritdoc />
    protected override Vehicle Map(SqliteDataReader reader)
    {
        return new Vehicle
        {
            Id = reader.ReadInt(0),
            LicensePlate = reader.ReadText(1),
            BrandModel = reader.ReadText(2),
            Color = reader.ReadText(3),
            OwnerId = reader.ReadNullableInt(4)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(Vehicle entity)
    {
        return new object?[] { entity.LicensePlate, entity.BrandModel, entity.Color, entity.OwnerId };
    }
}
