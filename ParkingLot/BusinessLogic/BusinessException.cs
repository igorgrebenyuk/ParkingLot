namespace ParkingLot.BusinessLogic;

/// <summary>Нарушение бизнес-правила; текст сообщения предназначен для пользователя.</summary>
public class BusinessException : Exception
{
    /// <summary>Создает исключение с сообщением для пользователя.</summary>
    /// <param name="message">Описание ошибки и порядок ее исправления.</param>
    public BusinessException(string message) : base(message)
    {
    }
}
