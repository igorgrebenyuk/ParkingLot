using ParkingLot.BusinessLogic.Models;
using ParkingLot.Entities;

namespace ParkingLot.Presentation.Forms;

/// <summary>Клиентская база: владельцы и их автомобили.</summary>
public sealed class OwnerForm : BaseForm
{
    private readonly ApplicationServices services;
    private readonly DataGridView ownersGrid = ControlFactory.CreateGrid();

    private readonly TextBox fullNameTextBox = ControlFactory.CreateTextBox(100);
    private readonly TextBox phoneTextBox = ControlFactory.CreateTextBox(20);
    private readonly ComboBox statusComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox benefitComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox cardTextBox = ControlFactory.CreateTextBox(30);
    private readonly ComboBox tariffComboBox = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

    private readonly TextBox plateTextBox = ControlFactory.CreateTextBox(12);
    private readonly TextBox brandTextBox = ControlFactory.CreateTextBox(50);
    private readonly TextBox colorTextBox = ControlFactory.CreateTextBox(30);

    private readonly Button newButton = ControlFactory.CreateButton("Новый", false);
    private readonly Button saveButton = ControlFactory.CreateButton("Сохранить", true);
    private readonly Button attachButton = ControlFactory.CreateButton("Привязать ТС", false);
    private readonly Button deleteButton = ControlFactory.CreateButton("Удалить", false);
    private readonly Button backButton = ControlFactory.CreateButton("Назад", false);

    private Owner? selectedOwner;

    /// <summary>Создает окно клиентской базы.</summary>
    /// <param name="services">Сервисы приложения.</param>
    public OwnerForm(ApplicationServices services) : base("клиенты", new Size(1100, 640))
    {
        this.services = services;
        BuildLayout();
        FillLookups();
        WireEvents();
        ReloadOwners();
        StartNewOwner();
    }

    private void BuildLayout()
    {
        ConfigureGrid();
        Panel editor = new Panel { Dock = DockStyle.Right, Width = 400, Padding = new Padding(6), AutoScroll = true };
        editor.Controls.Add(BuildButtonsPanel());
        editor.Controls.Add(BuildVehicleGroup());
        editor.Controls.Add(BuildOwnerGroup());

        Panel gridHost = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        gridHost.Controls.Add(ownersGrid);
        Controls.Add(gridHost);
        Controls.Add(editor);
    }

    private void ConfigureGrid()
    {
        ownersGrid.Columns.Add("FullName", "ФИО");
        ownersGrid.Columns.Add("Phone", "Телефон");
        ownersGrid.Columns.Add("Status", "Статус");
        ownersGrid.Columns.Add("Benefit", "Льгота");
        ownersGrid.Columns.Add("Card", "Дисконтная карта");
        ownersGrid.Columns.Add("Plates", "Госномера");
        ownersGrid.Columns.Add("Tariff", "Тариф");
        ownersGrid.TabIndex = 0;
    }

    private GroupBox BuildOwnerGroup()
    {
        GroupBox group = ControlFactory.CreateGroup("Данные владельца");
        TableLayoutPanel table = ControlFactory.CreateFieldTable();
        ControlFactory.AddRow(table, "ФИО:", fullNameTextBox);
        ControlFactory.AddRow(table, "Телефон:", phoneTextBox);
        ControlFactory.AddRow(table, "Статус:", statusComboBox);
        ControlFactory.AddRow(table, "Льгота:", benefitComboBox);
        ControlFactory.AddRow(table, "Дисконтная карта:", cardTextBox);
        ControlFactory.AddRow(table, "Тариф:", tariffComboBox);
        group.Controls.Add(table);
        group.TabIndex = 0;
        return group;
    }

    private GroupBox BuildVehicleGroup()
    {
        GroupBox group = ControlFactory.CreateGroup("Автомобиль");
        TableLayoutPanel table = ControlFactory.CreateFieldTable();
        plateTextBox.CharacterCasing = CharacterCasing.Upper;
        ControlFactory.AddRow(table, "Госномер:", plateTextBox);
        ControlFactory.AddRow(table, "Марка и модель:", brandTextBox);
        ControlFactory.AddRow(table, "Цвет:", colorTextBox);
        group.Controls.Add(table);
        group.TabIndex = 1;
        return group;
    }

    private Control BuildButtonsPanel()
    {
        FlowLayoutPanel panel = new FlowLayoutPanel { Dock = DockStyle.Top, AutoSize = true, Margin = new Padding(6) };
        panel.Controls.Add(newButton);
        panel.Controls.Add(saveButton);
        panel.Controls.Add(attachButton);
        panel.Controls.Add(deleteButton);
        panel.Controls.Add(backButton);
        panel.TabIndex = 2;
        return panel;
    }

    private void FillLookups()
    {
        foreach (ClientStatus status in Enum.GetValues<ClientStatus>())
        {
            statusComboBox.Items.Add(new ListItem<ClientStatus>(DisplayNames.ClientStatusText(status), status));
        }

        foreach (BenefitCategory category in Enum.GetValues<BenefitCategory>())
        {
            benefitComboBox.Items.Add(new ListItem<BenefitCategory>(DisplayNames.BenefitText(category), category));
        }

        tariffComboBox.Items.Add(new ListItem<int?>("По умолчанию", null));
        foreach (Tariff tariff in services.Owners.GetTariffs())
        {
            tariffComboBox.Items.Add(new ListItem<int?>(tariff.Name, tariff.Id));
        }
    }

    private void WireEvents()
    {
        ownersGrid.SelectionChanged += (sender, args) => OnGridSelectionChanged();
        newButton.Click += (sender, args) => StartNewOwner();
        saveButton.Click += (sender, args) => OnSaveClick();
        attachButton.Click += (sender, args) => OnAttachClick();
        deleteButton.Click += (sender, args) => OnDeleteClick();
        backButton.Click += (sender, args) => Close();
        CancelButton = backButton;
        phoneTextBox.KeyPress += OnPhoneKeyPress;
    }

    private static void OnPhoneKeyPress(object? sender, KeyPressEventArgs e)
    {
        bool allowed = char.IsDigit(e.KeyChar) || char.IsControl(e.KeyChar) || "+-() ".Contains(e.KeyChar);
        if (!allowed)
        {
            e.Handled = true;
        }
    }

    private void ReloadOwners()
    {
        Execute(() =>
        {
            ownersGrid.Rows.Clear();
            foreach (OwnerInfo info in services.Owners.GetOwners())
            {
                int rowIndex = ownersGrid.Rows.Add(
                    info.Owner.FullName,
                    info.Owner.Phone,
                    DisplayNames.ClientStatusText(info.Owner.Status),
                    DisplayNames.BenefitText(info.Owner.BenefitCategory),
                    info.Owner.DiscountCardNumber,
                    info.Plates,
                    info.TariffName);
                ownersGrid.Rows[rowIndex].Tag = info.Owner;
            }

            ownersGrid.ClearSelection();
        });
    }

    private void OnGridSelectionChanged()
    {
        if (ownersGrid.SelectedRows.Count == 0)
        {
            return;
        }

        if (ownersGrid.SelectedRows[0].Tag is Owner owner)
        {
            ShowOwner(owner);
        }
    }

    private void ShowOwner(Owner owner)
    {
        selectedOwner = owner;
        fullNameTextBox.Text = owner.FullName;
        phoneTextBox.Text = owner.Phone;
        cardTextBox.Text = owner.DiscountCardNumber;
        SelectItem(statusComboBox, owner.Status);
        SelectItem(benefitComboBox, owner.BenefitCategory);
        SelectItem(tariffComboBox, owner.TariffId);
        ClearVehicleFields();
        attachButton.Enabled = true;
        deleteButton.Enabled = true;
    }

    private void StartNewOwner()
    {
        selectedOwner = null;
        ownersGrid.ClearSelection();
        fullNameTextBox.Clear();
        phoneTextBox.Clear();
        cardTextBox.Clear();
        statusComboBox.SelectedIndex = 0;
        benefitComboBox.SelectedIndex = 0;
        tariffComboBox.SelectedIndex = 0;
        ClearVehicleFields();
        attachButton.Enabled = false;
        deleteButton.Enabled = false;
        fullNameTextBox.Focus();
    }

    private static void SelectItem<T>(ComboBox comboBox, T value)
    {
        foreach (object item in comboBox.Items)
        {
            if (item is ListItem<T> listItem && Equals(listItem.Value, value))
            {
                comboBox.SelectedItem = item;
                return;
            }
        }

        comboBox.SelectedIndex = 0;
    }

    private void ClearVehicleFields()
    {
        plateTextBox.Clear();
        brandTextBox.Clear();
        colorTextBox.Clear();
    }

    private Owner ReadOwnerFromFields()
    {
        Owner owner = selectedOwner ?? new Owner();
        owner.FullName = fullNameTextBox.Text;
        owner.Phone = phoneTextBox.Text;
        owner.DiscountCardNumber = cardTextBox.Text;
        owner.Status = ((ListItem<ClientStatus>)statusComboBox.SelectedItem!).Value;
        owner.BenefitCategory = ((ListItem<BenefitCategory>)benefitComboBox.SelectedItem!).Value;
        owner.TariffId = ((ListItem<int?>)tariffComboBox.SelectedItem!).Value;
        return owner;
    }

    private Vehicle ReadVehicleFromFields()
    {
        return new Vehicle
        {
            LicensePlate = plateTextBox.Text,
            BrandModel = brandTextBox.Text,
            Color = colorTextBox.Text
        };
    }

    private void OnSaveClick()
    {
        Execute(() =>
        {
            Owner owner = ReadOwnerFromFields();
            if (selectedOwner == null)
            {
                Vehicle? vehicle = plateTextBox.Text.Trim().Length > 0 ? ReadVehicleFromFields() : null;
                services.Owners.AddOwner(owner, vehicle);
            }
            else
            {
                services.Owners.UpdateOwner(owner);
            }

            MessageBoxHelper.ShowInfo("Данные владельца сохранены.");
            ReloadOwners();
            StartNewOwner();
        });
    }

    private void OnAttachClick()
    {
        Execute(() =>
        {
            if (selectedOwner == null)
            {
                MessageBoxHelper.ShowWarning("Выберите владельца в таблице, чтобы привязать к нему автомобиль.");
                return;
            }

            services.Owners.AttachVehicle(selectedOwner.Id, ReadVehicleFromFields());
            MessageBoxHelper.ShowInfo("Автомобиль привязан к владельцу.");
            ReloadOwners();
            StartNewOwner();
        });
    }

    private void OnDeleteClick()
    {
        Execute(() =>
        {
            if (selectedOwner == null)
            {
                MessageBoxHelper.ShowWarning("Выберите владельца в таблице, которого нужно удалить.");
                return;
            }

            string question = $"Удалить владельца «{selectedOwner.FullName}»? "
                + "Его автомобили останутся в базе без владельца. Действие нельзя отменить.";
            if (!MessageBoxHelper.Confirm(question))
            {
                return;
            }

            services.Owners.DeleteOwner(selectedOwner.Id);
            ReloadOwners();
            StartNewOwner();
        });
    }
}
