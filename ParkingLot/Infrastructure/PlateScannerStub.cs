using ParkingLot.BusinessLogic.Interfaces;

namespace ParkingLot.Infrastructure;

/// <summary>Заглушка сканера госномеров: номер вводится оператором вручную.</summary>
public class PlateScannerStub : IPlateScanner
{
    /// <inheritdoc />
    public string Scan()
    {
        return string.Empty;
    }
}
