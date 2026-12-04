namespace ParkingLot.Presentation;

/// <summary>Элемент выпадающего списка: отображаемый текст и связанное значение.</summary>
/// <typeparam name="T">Тип значения.</typeparam>
public class ListItem<T>
{
    /// <summary>Создает элемент списка.</summary>
    /// <param name="text">Отображаемый текст.</param>
    /// <param name="value">Значение.</param>
    public ListItem(string text, T value)
    {
        Text = text;
        Value = value;
    }

    /// <summary>Отображаемый текст.</summary>
    public string Text { get; }

    /// <summary>Значение элемента.</summary>
    public T Value { get; }

    /// <inheritdoc />
    public override string ToString()
    {
        return Text;
    }
}
