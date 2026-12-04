using System.Text;

namespace ParkingLot.Infrastructure;

/// <summary>Запись непредвиденных ошибок в файл журнала рядом с приложением.</summary>
public static class ErrorLogger
{
    /// <summary>Добавляет сведения об ошибке в файл Logs/errors.log.</summary>
    /// <param name="exception">Возникшее исключение.</param>
    public static void Write(Exception exception)
    {
        try
        {
            string folder = Path.Combine(AppContext.BaseDirectory, "Logs");
            Directory.CreateDirectory(folder);
            string path = Path.Combine(folder, "errors.log");
            string record = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} {exception}{Environment.NewLine}";
            File.AppendAllText(path, record, Encoding.UTF8);
        }
        catch (IOException)
        {
        }
        catch (UnauthorizedAccessException)
        {
        }
    }
}
