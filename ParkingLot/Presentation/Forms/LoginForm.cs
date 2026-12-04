using ParkingLot.Entities;

namespace ParkingLot.Presentation.Forms;

/// <summary>Окно входа в систему.</summary>
public sealed class LoginForm : BaseForm
{
    private readonly ApplicationServices services;
    private readonly TextBox loginTextBox = ControlFactory.CreateTextBox(50);
    private readonly TextBox passwordTextBox = ControlFactory.CreateTextBox(50);
    private readonly Button loginButton = ControlFactory.CreateButton("Войти", true);
    private readonly Button exitButton = ControlFactory.CreateButton("Выход", false);

    /// <summary>Создает окно входа.</summary>
    /// <param name="services">Сервисы приложения.</param>
    public LoginForm(ApplicationServices services) : base("вход", new Size(520, 360))
    {
        this.services = services;
        BuildLayout();
        AcceptButton = loginButton;
        CancelButton = exitButton;
        loginButton.Click += (sender, args) => OnLoginClick();
        exitButton.Click += (sender, args) => Close();
    }

    private void BuildLayout()
    {
        passwordTextBox.UseSystemPasswordChar = true;
        TableLayoutPanel fields = ControlFactory.CreateFieldTable();
        ControlFactory.AddRow(fields, "Логин:", loginTextBox);
        ControlFactory.AddRow(fields, "Пароль:", passwordTextBox);

        FlowLayoutPanel buttons = new FlowLayoutPanel
        {
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            Dock = DockStyle.Fill
        };
        buttons.Controls.Add(exitButton);
        buttons.Controls.Add(loginButton);
        ControlFactory.AddWideRow(fields, buttons);

        Label heading = new Label
        {
            Text = $"{AppInfo.ProductName}: вход в систему",
            Font = AppTheme.HeadingFont,
            ForeColor = AppTheme.PrimaryColor,
            AutoSize = true,
            Margin = new Padding(6, 6, 6, 12)
        };

        GroupBox group = ControlFactory.CreateGroup("Учетная запись");
        group.Dock = DockStyle.None;
        group.Anchor = AnchorStyles.None;
        group.MinimumSize = new Size(380, 0);
        group.Controls.Add(fields);

        TableLayoutPanel root = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 3 };
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        heading.Anchor = AnchorStyles.Bottom;
        root.Controls.Add(heading, 0, 0);
        root.Controls.Add(group, 0, 1);
        Controls.Add(root);

        loginTextBox.TabIndex = 0;
        passwordTextBox.TabIndex = 1;
        loginButton.TabIndex = 2;
        exitButton.TabIndex = 3;
    }

    private void OnLoginClick()
    {
        Execute(() =>
        {
            User user = services.Auth.Login(loginTextBox.Text, passwordTextBox.Text);
            passwordTextBox.Clear();
            OpenWorkplace(user);
        });
    }

    private void OpenWorkplace(User user)
    {
        Form workplace = user is Manager
            ? new ManagerForm(services, user)
            : new OperatorForm(services, user);
        Hide();
        workplace.ShowDialog();
        workplace.Dispose();
        Show();
        loginTextBox.Focus();
    }
}
