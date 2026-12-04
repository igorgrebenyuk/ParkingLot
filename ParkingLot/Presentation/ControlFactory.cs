namespace ParkingLot.Presentation;

/// <summary>Создание однотипных элементов управления с единым оформлением.</summary>
public static class ControlFactory
{
    /// <summary>Создает подпись.</summary>
    /// <param name="text">Текст подписи.</param>
    /// <returns>Подпись, выровненная по левому краю ячейки.</returns>
    public static Label CreateLabel(string text)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(3, 6, 3, 6)
        };
    }

    /// <summary>Создает поле ввода с ограничением длины.</summary>
    /// <param name="maxLength">Максимальное число символов.</param>
    /// <returns>Поле ввода, растягивающееся по ширине ячейки.</returns>
    public static TextBox CreateTextBox(int maxLength)
    {
        return new TextBox
        {
            MaxLength = maxLength,
            Dock = DockStyle.Fill,
            Margin = new Padding(3)
        };
    }

    /// <summary>Создает кнопку.</summary>
    /// <param name="text">Текст кнопки.</param>
    /// <param name="isPrimary">true для кнопки главного действия.</param>
    /// <returns>Оформленная кнопка.</returns>
    public static Button CreateButton(string text, bool isPrimary)
    {
        Button button = new Button
        {
            Text = text,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MinimumSize = new Size(110, 36),
            Margin = new Padding(3),
            UseVisualStyleBackColor = false
        };
        if (isPrimary)
        {
            AppTheme.StylePrimaryButton(button);
        }
        else
        {
            AppTheme.StyleSecondaryButton(button);
        }

        return button;
    }

    /// <summary>Создает таблицу из двух столбцов: подписи и поля.</summary>
    /// <returns>Пустая таблица, растущая по высоте.</returns>
    public static TableLayoutPanel CreateFieldTable()
    {
        TableLayoutPanel table = new TableLayoutPanel
        {
            ColumnCount = 2,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink
        };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        return table;
    }

    /// <summary>Добавляет в таблицу строку «подпись — элемент».</summary>
    /// <param name="table">Таблица.</param>
    /// <param name="labelText">Текст подписи.</param>
    /// <param name="control">Элемент управления.</param>
    public static void AddRow(TableLayoutPanel table, string labelText, Control control)
    {
        int row = table.RowCount;
        table.RowCount = row + 1;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(CreateLabel(labelText), 0, row);
        control.Dock = DockStyle.Fill;
        table.Controls.Add(control, 1, row);
    }

    /// <summary>Добавляет в таблицу строку, в которой элемент занимает оба столбца.</summary>
    /// <param name="table">Таблица.</param>
    /// <param name="control">Элемент управления.</param>
    public static void AddWideRow(TableLayoutPanel table, Control control)
    {
        int row = table.RowCount;
        table.RowCount = row + 1;
        table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        table.Controls.Add(control, 0, row);
        table.SetColumnSpan(control, 2);
    }

    /// <summary>Создает группу элементов с заголовком, растущую по содержимому.</summary>
    /// <param name="title">Заголовок группы.</param>
    /// <returns>Группа элементов.</returns>
    public static GroupBox CreateGroup(string title)
    {
        return new GroupBox
        {
            Text = title,
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Padding = new Padding(8, 6, 8, 8),
            Margin = new Padding(6)
        };
    }

    /// <summary>Создает таблицу данных только для чтения, растягивающуюся вместе с окном.</summary>
    /// <returns>Настроенная таблица без столбцов.</returns>
    public static DataGridView CreateGrid()
    {
        DataGridView grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            MultiSelect = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            RowHeadersVisible = false,
            BackgroundColor = Color.White,
            BorderStyle = BorderStyle.FixedSingle
        };
        grid.ColumnHeadersDefaultCellStyle.BackColor = AppTheme.PrimaryColor;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grid.EnableHeadersVisualStyles = false;
        return grid;
    }
}
