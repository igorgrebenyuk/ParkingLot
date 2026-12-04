using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Репозиторий пользователей; роль хранится в столбце Role.</summary>
public class UserRepository : RepositoryBase<User>, IUserRepository
{
    private const string OperatorRole = "Operator";
    private const string ManagerRole = "Manager";

    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    public UserRepository(DatabaseContext context) : base(context)
    {
    }

    /// <inheritdoc />
    protected override string TableName => "Users";

    /// <inheritdoc />
    protected override string[] Columns => new[] { "Login", "PasswordHash", "FullName", "Role" };

    /// <inheritdoc />
    public User? FindByLogin(string login)
    {
        return QuerySingle(SelectSql + " WHERE Login = @login", ("@login", login));
    }

    /// <inheritdoc />
    protected override User Map(SqliteDataReader reader)
    {
        string role = reader.ReadText(4);
        User user = role == ManagerRole ? new Manager() : new Operator();
        user.Id = reader.ReadInt(0);
        user.Login = reader.ReadText(1);
        user.PasswordHash = reader.ReadText(2);
        user.FullName = reader.ReadText(3);
        return user;
    }

    /// <inheritdoc />
    protected override object?[] GetValues(User entity)
    {
        string role = entity is Manager ? ManagerRole : OperatorRole;
        return new object?[] { entity.Login, entity.PasswordHash, entity.FullName, role };
    }
}
