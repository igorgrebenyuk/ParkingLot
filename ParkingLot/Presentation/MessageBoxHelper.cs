namespace ParkingLot.Presentation;

/// <summary>Единый способ показа ошибок, предупреждений, информации и запросов подтверждения.</summary>
public static class MessageBoxHelper
{
    /// <summary>Показывает сообщение об ошибке.</summary>
    /// <param name="text">Текст сообщения.</param>
    public static void ShowError(string text)
    {
        MessageBox.Show(text, AppInfo.BuildTitle("ошибка"), MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    /// <summary>Показывает предупреждение.</summary>
    /// <param name="text">Текст сообщения.</param>
    public static void ShowWarning(string text)
    {
        MessageBox.Show(text, AppInfo.BuildTitle("предупреждение"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Показывает информационное сообщение.</summary>
    /// <param name="text">Текст сообщения.</param>
    public static void ShowInfo(string text)
    {
        MessageBox.Show(text, AppInfo.BuildTitle("информация"), MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    /// <summary>Запрашивает подтверждение действия; по умолчанию выбран ответ «Нет».</summary>
    /// <param name="text">Текст вопроса.</param>
    /// <returns>true, если пользователь подтвердил действие.</returns>
    public static bool Confirm(string text)
    {
        DialogResult answer = MessageBox.Show(
            text,
            AppInfo.BuildTitle("подтверждение"),
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);
        return answer == DialogResult.Yes;
    }
}
