namespace ParkingLot.Presentation;

/// <summary>Цвета и шрифты приложения. Значения заменяются в одном месте при получении руководства по стилю.</summary>
public static class AppTheme
{
    /// <summary>Основной цвет интерфейса.</summary>
    public static readonly Color PrimaryColor = Color.FromArgb(31, 78, 121);

    /// <summary>Цвет фона окон.</summary>
    public static readonly Color BackgroundColor = Color.FromArgb(245, 247, 250);

    /// <summary>Цвет текста.</summary>
    public static readonly Color TextColor = Color.FromArgb(33, 37, 41);

    /// <summary>Цвет свободного места.</summary>
    public static readonly Color FreePlaceColor = Color.FromArgb(76, 175, 80);

    /// <summary>Цвет занятого места.</summary>
    public static readonly Color OccupiedPlaceColor = Color.FromArgb(229, 57, 53);

    /// <summary>Цвет места с автомобилем-должником.</summary>
    public static readonly Color DebtorPlaceColor = Color.FromArgb(255, 193, 7);

    /// <summary>Основной шрифт.</summary>
    public static readonly Font BaseFont = new Font("Segoe UI", 10F);

    /// <summary>Шрифт заголовков и важных значений.</summary>
    public static readonly Font HeadingFont = new Font("Segoe UI Semibold", 12F);

    /// <summary>Применяет оформление к окну.</summary>
    /// <param name="form">Окно.</param>
    public static void Apply(Form form)
    {
        form.BackColor = BackgroundColor;
        form.ForeColor = TextColor;
        form.Font = BaseFont;
    }

    /// <summary>Оформляет кнопку главного действия.</summary>
    /// <param name="button">Кнопка.</param>
    public static void StylePrimaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = PrimaryColor;
        button.ForeColor = Color.White;
        button.Cursor = Cursors.Hand;
    }

    /// <summary>Оформляет кнопку второстепенного действия.</summary>
    /// <param name="button">Кнопка.</param>
    public static void StyleSecondaryButton(Button button)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = PrimaryColor;
        button.BackColor = Color.White;
        button.ForeColor = PrimaryColor;
        button.Cursor = Cursors.Hand;
    }

    /// <summary>Возвращает цвет места по его состоянию.</summary>
    /// <param name="state">Состояние места.</param>
    /// <returns>Зеленый, красный или желтый цвет.</returns>
    public static Color GetPlaceColor(Entities.PlaceState state)
    {
        switch (state)
        {
            case Entities.PlaceState.Occupied:
                return OccupiedPlaceColor;
            case Entities.PlaceState.Debtor:
                return DebtorPlaceColor;
            default:
                return FreePlaceColor;
        }
    }
}
