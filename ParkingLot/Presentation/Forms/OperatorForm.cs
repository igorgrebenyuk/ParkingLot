using ParkingLot.BusinessLogic.Models;
using ParkingLot.Entities;

namespace ParkingLot.Presentation.Forms;

/// <summary>АРМ Оператора: въезд, выезд, расчет и оплата, карта парковочных мест.</summary>
public sealed class OperatorForm : BaseForm
{
    private readonly ApplicationServices services;
    private readonly User currentUser;

    private readonly TextBox plateTextBox = ControlFactory.CreateTextBox(12);
    private readonly TextBox brandTextBox = ControlFactory.CreateTextBox(50);
    private readonly TextBox colorTextBox = ControlFactory.CreateTextBox(30);
    private readonly Button scanButton = ControlFactory.CreateButton("Распознать (F2)", false);
    private readonly Button entryButton = ControlFactory.CreateButton("Въезд (F3)", true);
    private readonly Button exitButton = ControlFactory.CreateButton("Выезд (F4)", true);

    private readonly Label billPlateLabel = new Label { AutoSize = true };
    private readonly Label billDurationLabel = new Label { AutoSize = true };
    private readonly Label billCostLabel = new Label { AutoSize = true };
    private readonly Label billDiscountLabel = new Label { AutoSize = true };
    private readonly Label billDebtLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly TextBox cardTextBox = ControlFactory.CreateTextBox(23);
    private readonly NumericUpDown cashNumeric = new NumericUpDown
    {
        DecimalPlaces = 2,
        Maximum = 1000000,
        ThousandsSeparator = true
    };
    private readonly Button payCardButton = ControlFactory.CreateButton("Картой (F5)", true);
    private readonly Button payCashButton = ControlFactory.CreateButton("Наличными (F6)", true);

    private readonly Button ownersButton = ControlFactory.CreateButton("Клиенты (F7)", false);
    private readonly Button refreshButton = ControlFactory.CreateButton("Обновить (F8)", false);
    private readonly Button logoutButton = ControlFactory.CreateButton("Выйти (F10)", false);

    private readonly FlowLayoutPanel placesPanel = new FlowLayoutPanel
    {
        Dock = DockStyle.Fill,
        AutoScroll = true,
        WrapContents = true
    };

    private ExitResult? currentExit;

    /// <summary>Создает окно оператора.</summary>
    /// <param name="services">Сервисы приложения.</param>
    /// <param name="user">Вошедший оператор.</param>
    public OperatorForm(ApplicationServices services, User user) : base("АРМ Оператора", new Size(1100, 700))
    {
        this.services = services;
        currentUser = user;
        BuildLayout();
        WireEvents();
        ShowBill(null);
        RefreshPlaceMap();
    }

    private void BuildLayout()
    {
        KeyPreview = true;
        TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(8) };
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));

        Panel left = new Panel { Dock = DockStyle.Fill, AutoScroll = true };
        left.Controls.Add(BuildBottomPanel());
        left.Controls.Add(BuildPaymentGroup());
        left.Controls.Add(BuildRegistrationGroup());
        root.Controls.Add(left, 0, 0);
        root.Controls.Add(BuildPlacesGroup(), 1, 0);
        Controls.Add(root);
    }

    private GroupBox BuildRegistrationGroup()
    {
        GroupBox group = ControlFactory.CreateGroup("Регистрация въезда и выезда");
        TableLayoutPanel table = ControlFactory.CreateFieldTable();
        plateTextBox.CharacterCasing = CharacterCasing.Upper;
        ControlFactory.AddRow(table, "Госномер:", plateTextBox);
        ControlFactory.AddRow(table, "Марка и модель:", brandTextBox);
        ControlFactory.AddRow(table, "Цвет:", colorTextBox);
        FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        buttons.Controls.Add(scanButton);
        buttons.Controls.Add(entryButton);
        buttons.Controls.Add(exitButton);
        ControlFactory.AddWideRow(table, buttons);
        group.Controls.Add(table);
        group.TabIndex = 0;
        plateTextBox.TabIndex = 0;
        brandTextBox.TabIndex = 1;
        colorTextBox.TabIndex = 2;
        buttons.TabIndex = 3;
        return group;
    }

    private GroupBox BuildPaymentGroup()
    {
        GroupBox group = ControlFactory.CreateGroup("Расчет и оплата");
        TableLayoutPanel table = ControlFactory.CreateFieldTable();
        ControlFactory.AddRow(table, "Автомобиль:", billPlateLabel);
        ControlFactory.AddRow(table, "Время на стоянке:", billDurationLabel);
        ControlFactory.AddRow(table, "Начислено:", billCostLabel);
        ControlFactory.AddRow(table, "Скидка:", billDiscountLabel);
        ControlFactory.AddRow(table, "К оплате:", billDebtLabel);
        ControlFactory.AddRow(table, "Номер карты:", cardTextBox);
        ControlFactory.AddRow(table, "Внесено наличными:", cashNumeric);
        FlowLayoutPanel buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        buttons.Controls.Add(payCardButton);
        buttons.Controls.Add(payCashButton);
        ControlFactory.AddWideRow(table, buttons);
        group.Controls.Add(table);
        group.TabIndex = 1;
        cardTextBox.TabIndex = 0;
        cashNumeric.TabIndex = 1;
        buttons.TabIndex = 2;
        return group;
    }

    private Control BuildBottomPanel()
    {
        FlowLayoutPanel panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Margin = new Padding(6) };
        panel.Controls.Add(ownersButton);
        panel.Controls.Add(refreshButton);
        panel.Controls.Add(logoutButton);
        panel.TabIndex = 2;
        return panel;
    }

    private Control BuildPlacesGroup()
    {
        GroupBox group = new GroupBox { Text = "Парковочные места", Dock = DockStyle.Fill, Padding = new Padding(8) };
        FlowLayoutPanel legend = new FlowLayoutPanel { Dock = DockStyle.Bottom, AutoSize = true };
        legend.Controls.Add(CreateLegendItem("Свободно", AppTheme.FreePlaceColor));
        legend.Controls.Add(CreateLegendItem("Занято", AppTheme.OccupiedPlaceColor));
        legend.Controls.Add(CreateLegendItem("Автомобиль-должник", AppTheme.DebtorPlaceColor));
        group.Controls.Add(placesPanel);
        group.Controls.Add(legend);
        return group;
    }

    private static Label CreateLegendItem(string text, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            BackColor = color,
            ForeColor = Color.Black,
            Padding = new Padding(8, 4, 8, 4),
            Margin = new Padding(4)
        };
    }

    private void WireEvents()
    {
        scanButton.Click += (sender, args) => OnScanClick();
        entryButton.Click += (sender, args) => OnEntryClick();
        exitButton.Click += (sender, args) => OnExitClick();
        payCardButton.Click += (sender, args) => OnPayCardClick();
        payCashButton.Click += (sender, args) => OnPayCashClick();
        ownersButton.Click += (sender, args) => OnOpenOwnersClick();
        refreshButton.Click += (sender, args) => RefreshPlaceMap();
        logoutButton.Click += (sender, args) => Close();
        plateTextBox.KeyDown += OnPlateKeyDown;
        KeyDown += OnKeyDown;
    }

    private void OnPlateKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            OnEntryClick();
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        bool handled = true;
        switch (e.KeyCode)
        {
            case Keys.F1:
                ShowHotkeysHelp();
                break;
            case Keys.F2:
                OnScanClick();
                break;
            case Keys.F3:
                OnEntryClick();
                break;
            case Keys.F4:
                OnExitClick();
                break;
            case Keys.F5:
                OnPayCardClick();
                break;
            case Keys.F6:
                OnPayCashClick();
                break;
            case Keys.F7:
                OnOpenOwnersClick();
                break;
            case Keys.F8:
                RefreshPlaceMap();
                break;
            case Keys.F10:
                Close();
                break;
            default:
                handled = false;
                break;
        }

        if (handled)
        {
            e.Handled = true;
            e.SuppressKeyPress = true;
        }
    }

    private static void ShowHotkeysHelp()
    {
        MessageBoxHelper.ShowInfo(
            "Горячие клавиши:\n"
            + "Enter в поле госномера — зарегистрировать въезд\n"
            + "Tab — следующее поле\n"
            + "F2 — распознать номер сканером\n"
            + "F3 — въезд, F4 — выезд\n"
            + "F5 — оплата картой, F6 — оплата наличными\n"
            + "F7 — клиенты, F8 — обновить карту мест\n"
            + "F10 — выйти");
    }

    private void OnScanClick()
    {
        Execute(() =>
        {
            string plate = services.Parking.ScanPlate();
            if (plate.Length == 0)
            {
                MessageBoxHelper.ShowInfo("Сканер не распознал номер или не подключен. Введите госномер вручную.");
                plateTextBox.Focus();
                return;
            }

            plateTextBox.Text = plate;
        });
    }

    private void OnEntryClick()
    {
        Execute(() =>
        {
            EntryResult result = services.Parking.RegisterEntry(
                plateTextBox.Text, brandTextBox.Text, colorTextBox.Text, currentUser.Id);
            MessageBoxHelper.ShowInfo(
                $"Въезд зарегистрирован.\nАвтомобиль: {result.LicensePlate}\nМесто: {result.PlaceNumber}\n"
                + $"Время въезда: {result.Session.EntryTime:dd.MM.yyyy HH:mm:ss}");
            ClearRegistrationFields();
            RefreshPlaceMap();
        });
    }

    private void OnExitClick()
    {
        Execute(() =>
        {
            ExitResult result = services.Parking.RegisterExit(plateTextBox.Text);
            ShowBill(result);
            RefreshPlaceMap();
            cardTextBox.Focus();
        });
    }

    private void OnPayCardClick()
    {
        Execute(() =>
        {
            ExitResult? exit = RequireExit();
            if (exit == null)
            {
                return;
            }

            string question = $"Списать {DisplayNames.MoneyText(exit.Payment.Debt)} с банковской карты? Операцию нельзя отменить.";
            if (exit.Payment.Debt > 0m && !MessageBoxHelper.Confirm(question))
            {
                return;
            }

            ShowPaymentResult(services.Payments.ProcessCardPayment(exit.Payment, cardTextBox.Text));
        });
    }

    private void OnPayCashClick()
    {
        Execute(() =>
        {
            ExitResult? exit = RequireExit();
            if (exit == null)
            {
                return;
            }

            ShowPaymentResult(services.Payments.AcceptCashPayment(exit.Payment, cashNumeric.Value));
        });
    }

    private void OnOpenOwnersClick()
    {
        Execute(() =>
        {
            using OwnerForm ownerForm = new OwnerForm(services);
            ownerForm.ShowDialog(this);
            RefreshPlaceMap();
        });
    }

    private ExitResult? RequireExit()
    {
        if (currentExit == null)
        {
            MessageBoxHelper.ShowWarning("Сначала зарегистрируйте выезд (F4): оплата принимается только после расчета стоимости.");
        }

        return currentExit;
    }

    private void ShowPaymentResult(PaymentResult result)
    {
        if (result.IsSuccess)
        {
            MessageBoxHelper.ShowInfo(result.Message + " Чек сформирован, шлагбаум открыт.");
        }
        else
        {
            MessageBoxHelper.ShowWarning(result.Message);
        }

        ShowBill(null);
        ClearRegistrationFields();
        RefreshPlaceMap();
    }

    private void ShowBill(ExitResult? exit)
    {
        currentExit = exit;
        bool hasBill = exit != null;
        payCardButton.Enabled = hasBill;
        payCashButton.Enabled = hasBill;
        cardTextBox.Enabled = hasBill;
        cashNumeric.Enabled = hasBill;
        if (exit == null)
        {
            billPlateLabel.Text = "—";
            billDurationLabel.Text = "—";
            billCostLabel.Text = "—";
            billDiscountLabel.Text = "—";
            billDebtLabel.Text = "—";
            cardTextBox.Clear();
            cashNumeric.Value = 0;
            return;
        }

        billPlateLabel.Text = exit.LicensePlate;
        billDurationLabel.Text = DisplayNames.DurationText(exit.Session.GetDuration());
        billCostLabel.Text = DisplayNames.MoneyText(exit.Payment.AccruedCost);
        billDiscountLabel.Text = DisplayNames.MoneyText(exit.Payment.DiscountAmount);
        billDebtLabel.Text = DisplayNames.MoneyText(exit.Payment.Debt);
        cashNumeric.Value = Math.Min(cashNumeric.Maximum, exit.Payment.Debt);
    }

    private void ClearRegistrationFields()
    {
        plateTextBox.Clear();
        brandTextBox.Clear();
        colorTextBox.Clear();
        plateTextBox.Focus();
    }

    private void RefreshPlaceMap()
    {
        Execute(() =>
        {
            placesPanel.SuspendLayout();
            placesPanel.Controls.Clear();
            foreach (PlaceInfo info in services.Parking.GetPlaceMap())
            {
                placesPanel.Controls.Add(CreatePlaceTile(info));
            }

            placesPanel.ResumeLayout();
        });
    }

    private Label CreatePlaceTile(PlaceInfo info)
    {
        Label tile = new Label
        {
            Text = $"{info.Place.Number}\n{info.LicensePlate}",
            Size = new Size(112, 58),
            TextAlign = ContentAlignment.MiddleCenter,
            BackColor = AppTheme.GetPlaceColor(info.Place.State),
            ForeColor = Color.Black,
            Margin = new Padding(4),
            Tag = info.LicensePlate
        };
        tile.Click += (sender, args) => OnPlaceTileClick(info.LicensePlate);
        return tile;
    }

    private void OnPlaceTileClick(string licensePlate)
    {
        if (licensePlate.Length > 0)
        {
            plateTextBox.Text = licensePlate;
            plateTextBox.Focus();
        }
    }
}
