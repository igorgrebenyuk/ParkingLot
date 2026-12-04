using System.Globalization;
using System.Text;
using ParkingLot.BusinessLogic.Interfaces;
using ParkingLot.Entities;

namespace ParkingLot.Infrastructure;

/// <summary>Заглушка принтера чеков: сохраняет чек в текстовый файл.</summary>
public class ReceiptPrinterStub : IReceiptPrinter
{
    private readonly string folder;

    /// <summary>Создает принтер, сохраняющий чеки в указанную папку.</summary>
    /// <param name="folder">Папка для файлов чеков.</param>
    public ReceiptPrinterStub(string folder)
    {
        this.folder = folder;
    }

    /// <inheritdoc />
    public void Print(Payment payment)
    {
        Directory.CreateDirectory(folder);
        string path = Path.Combine(folder, $"receipt_{payment.SessionId}_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
        StringBuilder text = new StringBuilder();
        text.AppendLine("ЧЕК ОБ ОПЛАТЕ ПАРКОВКИ");
        text.AppendLine($"Сессия: {payment.SessionId}");
        text.AppendLine($"Начислено: {payment.AccruedCost.ToString("N2", CultureInfo.CurrentCulture)} руб.");
        text.AppendLine($"Скидка: {payment.DiscountAmount.ToString("N2", CultureInfo.CurrentCulture)} руб.");
        text.AppendLine($"Оплачено: {payment.Prepayment.ToString("N2", CultureInfo.CurrentCulture)} руб.");
        text.AppendLine($"Время: {payment.PaidAt:dd.MM.yyyy HH:mm:ss}");
        File.WriteAllText(path, text.ToString(), Encoding.UTF8);
    }
}
