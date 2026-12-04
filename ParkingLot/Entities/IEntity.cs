namespace ParkingLot.Entities;

/// <summary>Сущность с числовым идентификатором.</summary>
public interface IEntity
{
    /// <summary>Идентификатор записи в базе данных.</summary>
    int Id { get; set; }
}
