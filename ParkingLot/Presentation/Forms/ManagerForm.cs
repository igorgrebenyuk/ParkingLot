using ParkingLot.BusinessLogic.Models;
using ParkingLot.Entities;

namespace ParkingLot.Presentation.Forms;

/// <summary>АРМ Управляющего: должники, блокировка выезда и отчеты.</summary>
public sealed class ManagerForm : BaseForm
{
    private const int WeekDays = 7;

    private readonly ApplicationServices services;
    private readonly DataGridView debtorsGrid = ControlFactory.CreateGrid();
    private readonly Button refreshButton = ControlFactory.CreateButton("Обновить", false);
    private readonly Button releaseButton = ControlFactory.CreateButton("Снять блокировку", true);

    private readonly ComboBox periodComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 230 };
    private readonly DateTimePicker dateTimePicker = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 130 };
    private readonly Button buildReportButton = ControlFactory.CreateButton("Сформировать", true);
    private readonly Label revenueLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly Label expectedDebtLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly Label discountsLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly Label peakHoursLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly Label averageStayLabel = new Label { AutoSize = true, Font = AppTheme.HeadingFont };
    private readonly Button logoutButton = ControlFactory.CreateButton("Выйти", false);

    /// <summary>Создает окно управляющего.</summary>
    /// <param name="services">Сервисы приложения.</param>
    /// <param name="user">Вошедший управляющий.</param>
    public ManagerForm(ApplicationServices services, User user) : base("АРМ Управляющего", new Size(1000, 640))
    {
        this.services = services;
        BuildLayout();
        WireEvents();
        ReloadDebtors();
    }

    private void BuildLayout()
    {
        TabControl tabs = new TabControl { Dock = DockStyle.Fill };
        TabPage debtorsPage = new TabPage("Должники");
        debtorsPage.Controls.Add(BuildDebtorsTab());
        TabPage reportsPage = new TabPage("Отчеты");
        reportsPage.Controls.Add(BuildReportsTab());
        tabs.TabPages.Add(debtorsPage);
        tabs.TabPages.Add(reportsPage);

        FlowLayoutPanel bottom = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            Padding = new Padding(6)
        };
        bottom.Controls.Add(logoutButton);

        Controls.Add(tabs);
        Controls.Add(bottom);
        CancelButton = logoutButton;
        tabs.TabIndex = 0;
        bottom.TabIndex = 1;
    }

    private Control BuildDebtorsTab()
    {
        debtorsGrid.Columns.Add("Plate", "Госномер");
        debtorsGrid.Columns.Add("Place", "Место");
        debtorsGrid.Columns.Add("Debt", "Долг, руб.");
        debtorsGrid.Columns.Add("AddedAt", "Внесен в список");
        debtorsGrid.TabIndex = 0;

        FlowLayoutPanel buttons = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        buttons.Controls.Add(refreshButton);
        buttons.Controls.Add(releaseButton);
        buttons.TabIndex = 1;

        Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        host.Controls.Add(debtorsGrid);
        host.Controls.Add(buttons);
        return host;
    }

    private Control BuildReportsTab()
    {
        periodComboBox.Items.Add("День");
        periodComboBox.Items.Add("Неделя (7 дней с выбранной даты)");
        periodComboBox.Items.Add("Месяц (календарный)");
        periodComboBox.SelectedIndex = 0;

        FlowLayoutPanel filter = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Padding = new Padding(6) };
        filter.Controls.Add(ControlFactory.CreateLabel("Период:"));
        filter.Controls.Add(periodComboBox);
        filter.Controls.Add(ControlFactory.CreateLabel("Дата:"));
        filter.Controls.Add(dateTimePicker);
        filter.Controls.Add(buildReportButton);
        filter.TabIndex = 0;

        GroupBox financial = ControlFactory.CreateGroup("Финансовый отчет");
        TableLayoutPanel financialTable = ControlFactory.CreateFieldTable();
        ControlFactory.AddRow(financialTable, "Выручка:", revenueLabel);
        ControlFactory.AddRow(financialTable, "Ожидаемый доход от должников:", expectedDebtLabel);
        ControlFactory.AddRow(financialTable, "Предоставленные скидки:", discountsLabel);
        financial.Controls.Add(financialTable);

        GroupBox occupancy = ControlFactory.CreateGroup("Загруженность стоянки");
        TableLayoutPanel occupancyTable = ControlFactory.CreateFieldTable();
        ControlFactory.AddRow(occupancyTable, "Пиковые часы:", peakHoursLabel);
        ControlFactory.AddRow(occupancyTable, "Среднее время стоянки:", averageStayLabel);
        occupancy.Controls.Add(occupancyTable);

        Panel host = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8), AutoScroll = true };
        host.Controls.Add(occupancy);
        host.Controls.Add(financial);
        host.Controls.Add(filter);
        return host;
    }

    private void WireEvents()
    {
        refreshButton.Click += (sender, args) => ReloadDebtors();
        releaseButton.Click += (sender, args) => OnReleaseClick();
        buildReportButton.Click += (sender, args) => OnBuildReportClick();
        logoutButton.Click += (sender, args) => Close();
    }

    private void ReloadDebtors()
    {
        Execute(() =>
        {
            debtorsGrid.Rows.Clear();
            foreach (DebtorInfo debtor in services.Debts.GetDebtors())
            {
                int rowIndex = debtorsGrid.Rows.Add(
                    debtor.LicensePlate,
                    debtor.PlaceNumber,
                    debtor.DebtAmount.ToString("N2"),
                    debtor.AddedAt.ToString("dd.MM.yyyy HH:mm"));
                debtorsGrid.Rows[rowIndex].Tag = debtor;
            }

            debtorsGrid.ClearSelection();
        });
    }

    private void OnReleaseClick()
    {
        Execute(() =>
        {
            if (debtorsGrid.SelectedRows.Count == 0 || debtorsGrid.SelectedRows[0].Tag is not DebtorInfo debtor)
            {
                MessageBoxHelper.ShowWarning("Выберите автомобиль в списке должников, чтобы снять блокировку выезда.");
                return;
            }

            string question = $"Подтверждаете, что долг {DisplayNames.MoneyText(debtor.DebtAmount)} по автомобилю "
                + $"{debtor.LicensePlate} погашен? Блокировка будет снята, место освобождено. Действие нельзя отменить.";
            if (!MessageBoxHelper.Confirm(question))
            {
                return;
            }

            services.Debts.ReleaseDebtor(debtor.RecordId);
            ReloadDebtors();
        });
    }

    private void OnBuildReportClick()
    {
        Execute(() =>
        {
            DateRange period = BuildPeriod();
            FinancialReport financial = services.Reports.BuildFinancialReport(period);
            OccupancyReport occupancy = services.Reports.BuildOccupancyReport(period);
            revenueLabel.Text = DisplayNames.MoneyText(financial.Revenue);
            expectedDebtLabel.Text = DisplayNames.MoneyText(financial.ExpectedDebtIncome);
            discountsLabel.Text = DisplayNames.MoneyText(financial.DiscountsTotal);
            peakHoursLabel.Text = occupancy.PeakHours.Count == 0
                ? "нет данных за период"
                : string.Join(", ", occupancy.PeakHours.Select(hour => $"{hour:00}:00"));
            averageStayLabel.Text = DisplayNames.DurationText(occupancy.AverageStay);
        });
    }

    private DateRange BuildPeriod()
    {
        DateTime date = dateTimePicker.Value.Date;
        switch (periodComboBox.SelectedIndex)
        {
            case 1:
                return new DateRange(date, date.AddDays(WeekDays));
            case 2:
                DateTime monthStart = new DateTime(date.Year, date.Month, 1);
                return new DateRange(monthStart, monthStart.AddMonths(1));
            default:
                return new DateRange(date, date.AddDays(1));
        }
    }
}
