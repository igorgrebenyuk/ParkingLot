using System.Diagnostics;
using ParkingLot.BusinessLogic.Interfaces;

namespace ParkingLot.Infrastructure;

/// <summary>Заглушка шлагбаума: записывает действия в журнал отладки.</summary>
public class BarrierControllerStub : IBarrierController
{
    /// <inheritdoc />
    public void Open()
    {
        Debug.WriteLine("Шлагбаум открыт");
    }

    /// <inheritdoc />
    public void Close()
    {
        Debug.WriteLine("Шлагбаум закрыт");
    }
}
