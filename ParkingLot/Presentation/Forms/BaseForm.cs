using ParkingLot.BusinessLogic;
using ParkingLot.Infrastructure;

namespace ParkingLot.Presentation.Forms;

/// <summary>Базовое окно: заголовок, минимальный размер, оформление и безопасное выполнение действий.</summary>
public abstract class BaseForm : Form
{
    /// <summary>Создает окно.</summary>
    /// <param name="windowName">Название окна для заголовка.</param>
    /// <param name="minimumSize">Минимальный размер окна.</param>
    protected BaseForm(string windowName, Size minimumSize)
    {
        Text = AppInfo.BuildTitle(windowName);
        MinimumSize = minimumSize;
        Size = minimumSize;
        StartPosition = FormStartPosition.CenterScreen;
        AppTheme.Apply(this);
    }

    /// <summary>Выполняет действие пользователя; ошибки показываются сообщением и не завершают приложение.</summary>
    /// <param name="action">Выполняемое действие.</param>
    protected void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (BusinessException exception)
        {
            MessageBoxHelper.ShowWarning(exception.Message);
        }
        catch (Exception exception)
        {
            ErrorLogger.Write(exception);
            MessageBoxHelper.ShowError(
                "Произошла непредвиденная ошибка, действие не выполнено. Повторите попытку; "
                + "если ошибка повторяется, обратитесь к администратору. Подробности: " + exception.Message);
        }
    }
}
