namespace ParkingLot.BusinessLogic.Interfaces;

/// <summary>Управление шлагбаумом.</summary>
public interface IBarrierController
{
    /// <summary>Открывает шлагбаум.</summary>
    void Open();

    /// <summary>Закрывает шлагбаум.</summary>
    void Close();
}
