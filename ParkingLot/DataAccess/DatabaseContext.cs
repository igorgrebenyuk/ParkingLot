using Microsoft.Data.Sqlite;

namespace ParkingLot.DataAccess;

/// <summary>Подключение к базе данных SQLite и управление транзакциями (требование ACID из ТЗ).</summary>
public sealed class DatabaseContext : IDisposable
{
    private readonly SqliteConnection connection;
    private SqliteTransaction? transaction;

    /// <summary>Открывает подключение к базе данных.</summary>
    /// <param name="connectionString">Строка подключения SQLite.</param>
    public DatabaseContext(string connectionString)
    {
        connection = new SqliteConnection(connectionString);
        connection.Open();
        ExecuteNonQuery("PRAGMA foreign_keys = ON;");
        ExecuteNonQuery("PRAGMA synchronous = FULL;");
    }

    /// <summary>Признак того, что транзакция уже начата.</summary>
    public bool IsInTransaction
    {
        get { return transaction != null; }
    }

    /// <summary>Создает команду, привязанную к текущей транзакции.</summary>
    /// <param name="sql">Текст SQL-запроса.</param>
    /// <returns>Готовая к выполнению команда.</returns>
    public SqliteCommand CreateCommand(string sql)
    {
        SqliteCommand command = connection.CreateCommand();
        command.CommandText = sql;
        command.Transaction = transaction;
        return command;
    }

    /// <summary>Выполняет SQL-запрос без результата.</summary>
    /// <param name="sql">Текст SQL-запроса.</param>
    /// <returns>Число затронутых строк.</returns>
    public int ExecuteNonQuery(string sql)
    {
        using SqliteCommand command = CreateCommand(sql);
        return command.ExecuteNonQuery();
    }

    /// <summary>Возвращает идентификатор последней добавленной записи.</summary>
    /// <returns>Значение rowid последней вставки.</returns>
    public long GetLastInsertId()
    {
        using SqliteCommand command = CreateCommand("SELECT last_insert_rowid()");
        object? result = command.ExecuteScalar();
        return Convert.ToInt64(result);
    }

    /// <summary>Начинает транзакцию.</summary>
    public void BeginTransaction()
    {
        transaction = connection.BeginTransaction();
    }

    /// <summary>Фиксирует транзакцию.</summary>
    public void Commit()
    {
        transaction?.Commit();
        transaction?.Dispose();
        transaction = null;
    }

    /// <summary>Откатывает транзакцию.</summary>
    public void Rollback()
    {
        transaction?.Rollback();
        transaction?.Dispose();
        transaction = null;
    }

    /// <summary>Выполняет действие в транзакции; вложенные вызовы присоединяются к внешней транзакции.</summary>
    /// <param name="action">Выполняемое действие.</param>
    public void RunInTransaction(Action action)
    {
        RunInTransaction(() =>
        {
            action();
            return true;
        });
    }

    /// <summary>Выполняет функцию в транзакции; при исключении все изменения откатываются.</summary>
    /// <typeparam name="T">Тип результата.</typeparam>
    /// <param name="function">Выполняемая функция.</param>
    /// <returns>Результат функции.</returns>
    public T RunInTransaction<T>(Func<T> function)
    {
        if (IsInTransaction)
        {
            return function();
        }

        BeginTransaction();
        try
        {
            T result = function();
            Commit();
            return result;
        }
        catch
        {
            Rollback();
            throw;
        }
    }

    /// <summary>Закрывает подключение.</summary>
    public void Dispose()
    {
        transaction?.Dispose();
        connection.Dispose();
    }
}
