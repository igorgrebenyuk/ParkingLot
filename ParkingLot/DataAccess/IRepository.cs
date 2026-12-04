namespace ParkingLot.DataAccess;

/// <summary>Общие операции доступа к данным сущности.</summary>
/// <typeparam name="T">Тип сущности.</typeparam>
public interface IRepository<T>
{
    /// <summary>Находит запись по идентификатору.</summary>
    /// <param name="id">Идентификатор.</param>
    /// <returns>Сущность или null.</returns>
    T? GetById(int id);

    /// <summary>Возвращает все записи.</summary>
    /// <returns>Список сущностей.</returns>
    List<T> GetAll();

    /// <summary>Добавляет запись и записывает в сущность присвоенный идентификатор.</summary>
    /// <param name="entity">Новая сущность.</param>
    void Add(T entity);

    /// <summary>Обновляет запись.</summary>
    /// <param name="entity">Измененная сущность.</param>
    void Update(T entity);

    /// <summary>Удаляет запись.</summary>
    /// <param name="id">Идентификатор.</param>
    void Delete(int id);
}
