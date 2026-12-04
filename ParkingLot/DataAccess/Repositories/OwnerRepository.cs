using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий владельцев.</summary>
public class OwnerRepository : RepositoryBase<Owner>, IOwnerRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public OwnerRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Owners";

    /// <inheritdoc />
    protected override string[] Columns => new[]
    {
        "FullName", "Phone", "Status", "BenefitCategory", "DiscountCardNumber", "TariffId"
    };

    /// <inheritdoc />
    public Owner? FindByVehicleId(int vehicleId)
    {
        string sql = SelectSql + " WHERE Id IN (SELECT OwnerId FROM Vehicles WHERE Id = @vehicleId)";
        return QuerySingle(sql, ("@vehicleId", vehicleId));
    }

    /// <inheritdoc />
    protected override Owner Map(SqliteDataReader reader)
    {
        return new Owner
        {
            Id = reader.ReadInt(0),
            FullName = reader.ReadText(1),
            Phone = reader.ReadText(2),
            Status = reader.ReadEnum<ClientStatus>(3),
            BenefitCategory = reader.ReadEnum<BenefitCategory>(4),
            DiscountCardNumber = reader.ReadText(5),
            TariffId = reader.ReadNullableInt(6)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(Owner entity)
    {
        return new object?[]
        {
            entity.FullName, entity.Phone, entity.Status, entity.BenefitCategory,
            entity.DiscountCardNumber, entity.TariffId
        };
    }
}
