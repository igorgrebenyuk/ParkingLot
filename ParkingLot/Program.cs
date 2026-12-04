using ParkingLot.Infrastructure;
using ParkingLot.Presentation;
using ParkingLot.Presentation.Forms;

namespace ParkingLot;

/// <summary>Точка входа приложения.</summary>
internal static class Program
{
    private const string UnexpectedErrorText =
        "Произошла непредвиденная ошибка. Приложение продолжит работу, сохраненные данные не потеряны. "
        + "Повторите действие; если ошибка повторяется, обратитесь к администратору.";

    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += OnThreadException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;

        try
        {
            using ApplicationServices services = CreateServices();
            Application.Run(new LoginForm(services));
        }
        catch (Exception exception)
        {
            ErrorLogger.Write(exception);
            MessageBoxHelper.ShowError("Не удалось запустить приложение: " + exception.Message);
        }
    }

    private static ApplicationServices CreateServices()
    {
        string dataFolder = Path.Combine(AppContext.BaseDirectory, "Data");
        Directory.CreateDirectory(dataFolder);
        string databasePath = Path.Combine(dataFolder, "parking.db");
        string receiptsFolder = Path.Combine(AppContext.BaseDirectory, "Receipts");
        return ApplicationServices.Create($"Data Source={databasePath}", receiptsFolder);
    }

    private static void OnThreadException(object sender, ThreadExceptionEventArgs e)
    {
        ErrorLogger.Write(e.Exception);
        MessageBoxHelper.ShowError(UnexpectedErrorText);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception exception)
        {
            ErrorLogger.Write(exception);
        }
    }
}
