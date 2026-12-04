using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий платежей.</summary>
public class PaymentRepository : RepositoryBase<Payment>, IPaymentRepository
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public PaymentRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Payments";

    /// <inheritdoc />
    protected override string[] Columns => new[]
    {
        "SessionId", "BaseCost", "AccruedCost", "DiscountAmount", "Prepayment", "Debt", "Status", "PaidAt"
    };

    /// <inheritdoc />
    public Payment? GetBySessionId(int sessionId)
    {
        return QuerySingle(SelectSql + " WHERE SessionId = @sessionId", ("@sessionId", sessionId));
    }

    /// <inheritdoc />
    public List<Payment> GetPaidInPeriod(DateRange period)
    {
        string sql = SelectSql + " WHERE PaidAt IS NOT NULL AND PaidAt >= @start AND PaidAt < @end ORDER BY Id";
        return Query(sql, ("@start", period.Start), ("@end", period.End));
    }

    /// <inheritdoc />
    public void ReplaceDiscounts(int paymentId, IEnumerable<int> discountIds)
    {
        using (SqliteCommand delete = Context.CreateCommand("DELETE FROM PaymentDiscounts WHERE PaymentId = @paymentId"))
        {
            delete.Parameters.AddWithValue("@paymentId", paymentId);
            delete.ExecuteNonQuery();
        }

        foreach (int discountId in discountIds.Distinct())
        {
            string sql = "INSERT INTO PaymentDiscounts (PaymentId, DiscountId) VALUES (@paymentId, @discountId)";
            using SqliteCommand insert = Context.CreateCommand(sql);
            insert.Parameters.AddWithValue("@paymentId", paymentId);
            insert.Parameters.AddWithValue("@discountId", discountId);
            insert.ExecuteNonQuery();
        }
    }

    /// <inheritdoc />
    protected override Payment Map(SqliteDataReader reader)
    {
        return new Payment
        {
            Id = reader.ReadInt(0),
            SessionId = reader.ReadInt(1),
            BaseCost = reader.ReadMoney(2),
            AccruedCost = reader.ReadMoney(3),
            DiscountAmount = reader.ReadMoney(4),
            Prepayment = reader.ReadMoney(5),
            Debt = reader.ReadMoney(6),
            Status = reader.ReadEnum<PaymentStatus>(7),
            PaidAt = reader.ReadNullableTime(8)
        };
    }

    /// <inheritdoc />
    protected override object?[] GetValues(Payment entity)
    {
        return new object?[]
        {
            entity.SessionId, entity.BaseCost, entity.AccruedCost, entity.DiscountAmount,
            entity.Prepayment, entity.Debt, entity.Status, entity.PaidAt
        };
    }
}
