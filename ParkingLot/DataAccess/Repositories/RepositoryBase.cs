using System.Globalization;
using Microsoft.Data.Sqlite;
using ParkingLot.Entities;

namespace ParkingLot.DataAccess.Repositories;

/// <summary>Базовый репозиторий: формирует SQL-запросы по списку столбцов таблицы.</summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public abstract class RepositoryBase<T> : IRepository<T>
    where T : class, IEntity
{
    /// <summary>Создает репозиторий.</summary>
    /// <param name="context">Контекст базы данных.</param>
    protected RepositoryBase(DatabaseContext context)
    {
        Context = context;
    }

    /// <summary>Контекст базы данных.</summary>
    protected DatabaseContext Context { get; }

    /// <summary>Имя таблицы.</summary>
    protected abstract string TableName { get; }

    /// <summary>Столбцы таблицы без идентификатора.</summary>
    protected abstract string[] Columns { get; }

    /// <summary>Запрос выборки всех столбцов; идентификатор стоит первым.</summary>
    protected string SelectSql
    {
        get { return $"SELECT Id, {string.Join(", ", Columns)} FROM {TableName}"; }
    }

    /// <summary>Создает сущность из строки результата запроса.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <returns>Сущность.</returns>
    protected abstract T Map(SqliteDataReader reader);

    /// <summary>Возвращает значения столбцов в порядке, заданном в Columns.</summary>
    /// <param name="entity">Сущность.</param>
    /// <returns>Значения для параметров запроса.</returns>
    protected abstract object?[] GetValues(T entity);

    /// <inheritdoc />
    public T? GetById(int id)
    {
        return QuerySingle(SelectSql + " WHERE Id = @id", ("@id", id));
    }

    /// <inheritdoc />
    public List<T> GetAll()
    {
        return Query(SelectSql + " ORDER BY Id");
    }

    /// <inheritdoc />
    public void Add(T entity)
    {
        string names = string.Join(", ", Columns);
        string placeholders = string.Join(", ", Columns.Select(column => "@" + column));
        string sql = $"INSERT INTO {TableName} ({names}) VALUES ({placeholders})";
        using SqliteCommand command = Context.CreateCommand(sql);
        BindValues(command, entity);
        command.ExecuteNonQuery();
        entity.Id = (int)Context.GetLastInsertId();
    }

    /// <inheritdoc />
    public void Update(T entity)
    {
        string assignments = string.Join(", ", Columns.Select(column => $"{column} = @{column}"));
        string sql = $"UPDATE {TableName} SET {assignments} WHERE Id = @Id";
        using SqliteCommand command = Context.CreateCommand(sql);
        BindValues(command, entity);
        command.Parameters.AddWithValue("@Id", entity.Id);
        command.ExecuteNonQuery();
    }

    /// <inheritdoc />
    public void Delete(int id)
    {
        using SqliteCommand command = Context.CreateCommand($"DELETE FROM {TableName} WHERE Id = @id");
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    /// <summary>Выполняет запрос и возвращает все найденные сущности.</summary>
    /// <param name="sql">Текст запроса.</param>
    /// <param name="parameters">Параметры запроса.</param>
    /// <returns>Список сущностей.</returns>
    protected List<T> Query(string sql, params (string Name, object? Value)[] parameters)
    {
        List<T> result = new List<T>();
        using SqliteCommand command = Context.CreateCommand(sql);
        foreach ((string name, object? value) in parameters)
        {
            command.Parameters.AddWithValue(name, ToDatabaseValue(value));
        }

        using SqliteDataReader reader = command.ExecuteReader();
        while (reader.Read())
        {
            result.Add(Map(reader));
        }

        return result;
    }

    /// <summary>Выполняет запрос и возвращает первую найденную сущность.</summary>
    /// <param name="sql">Текст запроса.</param>
    /// <param name="parameters">Параметры запроса.</param>
    /// <returns>Сущность или null.</returns>
    protected T? QuerySingle(string sql, params (string Name, object? Value)[] parameters)
    {
        List<T> found = Query(sql, parameters);
        return found.FirstOrDefault();
    }

    /// <summary>Преобразует значение в тип, который хранится в базе данных.</summary>
    /// <param name="value">Исходное значение.</param>
    /// <returns>Значение для параметра запроса.</returns>
    protected static object ToDatabaseValue(object? value)
    {
        switch (value)
        {
            case null:
                return DBNull.Value;
            case decimal money:
                return money.ToString(CultureInfo.InvariantCulture);
            case DateTime time:
                return time.ToString(SqliteReaderExtensions.DateTimeFormat, CultureInfo.InvariantCulture);
            case bool flag:
                return flag ? 1 : 0;
            case Enum enumValue:
                return Convert.ToInt32(enumValue);
            default:
                return value;
        }
    }

    private void BindValues(SqliteCommand command, T entity)
    {
        object?[] values = GetValues(entity);
        for (int index = 0; index < Columns.Length; index++)
        {
            command.Parameters.AddWithValue("@" + Columns[index], ToDatabaseValue(values[index]));
        }
    }
}
