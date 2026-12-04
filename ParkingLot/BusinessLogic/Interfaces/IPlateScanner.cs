namespace ParkingLot.BusinessLogic.Interfaces;

/// <summary>Сканер госномеров на въезде и выезде.</summary>
public interface IPlateScanner
{
    /// <summary>Распознает госномер автомобиля.</summary>
    /// <returns>Распознанный номер или пустая строка, если распознать не удалось.</returns>
    string Scan();
}
