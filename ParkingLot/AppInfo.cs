namespace ParkingLot;

/// <summary>Общие сведения о приложении.</summary>
public static class AppInfo
{
    /// <summary>Название компании-заказчика; входит в название приложения и заголовки окон.</summary>
    public const string CompanyName = "ParkingLot";

    /// <summary>Название программного модуля.</summary>
    public const string ProductName = "Автостоянка";

    /// <summary>Формирует заголовок окна.</summary>
    /// <param name="windowName">Название окна.</param>
    /// <returns>Заголовок вида «Компания — Автостоянка: окно».</returns>
    public static string BuildTitle(string windowName)
    {
        return $"{CompanyName} — {ProductName}: {windowName}";
    }
}
