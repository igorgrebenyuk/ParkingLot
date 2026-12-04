using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий скидок.</summary>
public class DiscountRepository : RepositoryBase<Discount>, IDiscountRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public DiscountRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Discounts";

    /// <inheritdoc />
    protected override string[] Columns => new[]
    {
        "Name", "Kind", "Percent", "FixedAmount", "MinDays", "Category"
    };

    /// <inheritdoc />
    protected override Discount Map(SqliteDataReader reader)
    {
        return new Discount
        {
            Id = reader.ReadInt(0),
            Name = reader.ReadText(1),
            Kind = reader.ReadEnum<DiscountKind>(2),
            Percent = reader.ReadMoney(3),
            FixedAmount = reader.ReadMoney(4),
            MinDays = reader.ReadInt(5),
            Category = reader.ReadEnum<BenefitCategory>(6)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(Discount entity)
    {
        return new object?[]
        {
            entity.Name, entity.Kind, entity.Percent, entity.FixedAmount, entity.MinDays, entity.Category
        };
    }
}
