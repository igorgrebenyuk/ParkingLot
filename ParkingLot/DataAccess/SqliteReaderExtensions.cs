using System.Globalization;
using Microsoft.Data.Sqlite;

namespace ParkingLot.DataAccess;

/// <summary>Методы чтения типизированных значений из результата запроса SQLite.</summary>
public static class SqliteReaderExtensions
{
    /// <summary>Формат хранения даты и времени в базе данных.</summary>
    public const string DateTimeFormat = "yyyy-MM-dd HH:mm:ss";

    /// <summary>Читает строку.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Текст значения.</returns>
    public static string ReadText(this SqliteDataReader reader, int index)
    {
        return reader.GetString(index);
    }

    /// <summary>Читает целое число.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Целое число.</returns>
    public static int ReadInt(this SqliteDataReader reader, int index)
    {
        return reader.GetInt32(index);
    }

    /// <summary>Читает целое число, которое может быть пустым.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Число или null.</returns>
    public static int? ReadNullableInt(this SqliteDataReader reader, int index)
    {
        if (reader.IsDBNull(index))
        {
            return null;
        }

        return reader.GetInt32(index);
    }

    /// <summary>Читает денежную сумму, хранящуюся как текст.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Сумма.</returns>
    public static decimal ReadMoney(this SqliteDataReader reader, int index)
    {
        return decimal.Parse(reader.GetString(index), CultureInfo.InvariantCulture);
    }

    /// <summary>Читает дату и время.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Дата и время.</returns>
    public static DateTime ReadTime(this SqliteDataReader reader, int index)
    {
        return DateTime.ParseExact(reader.GetString(index), DateTimeFormat, CultureInfo.InvariantCulture);
    }

    /// <summary>Читает дату и время, которые могут быть пустыми.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Дата и время или null.</returns>
    public static DateTime? ReadNullableTime(this SqliteDataReader reader, int index)
    {
        if (reader.IsDBNull(index))
        {
            return null;
        }

        return ReadTime(reader, index);
    }

    /// <summary>Читает значение перечисления, хранящееся как число.</summary>
    /// <typeparam name="TEnum">Тип перечисления.</typeparam>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Значение перечисления.</returns>
    public static TEnum ReadEnum<TEnum>(this SqliteDataReader reader, int index)
        where TEnum : struct, Enum
    {
        return (TEnum)Enum.ToObject(typeof(TEnum), reader.GetInt32(index));
    }

    /// <summary>Читает логическое значение, хранящееся как 0 или 1.</summary>
    /// <param name="reader">Результат запроса.</param>
    /// <param name="index">Номер столбца.</param>
    /// <returns>Логическое значение.</returns>
    public static bool ReadFlag(this SqliteDataReader reader, int index)
    {
        return reader.GetInt32(index) != 0;
    }
}
