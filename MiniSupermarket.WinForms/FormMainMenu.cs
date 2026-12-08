namespace MiniSupermarket.WinForms;

internal sealed class FormMainMenu : Form
{
    public FormMainMenu()
    {
        Text = $"MiniSupermarket - Chọn chức năng ({SessionManager.CurrentRole})";
        ClientSize = new Size(390, 194);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(20),
            ColumnCount = 1,
            RowCount = 3
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 33));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 34));

        var productsButton = new Button { Text = "&1. Nhóm sản phẩm", Dock = DockStyle.Fill };
        productsButton.Click += (_, _) =>
        {
            using var products = new FormCategoryManagement();
            products.ShowDialog(this);
        };

        var customersButton = new Button { Text = "&2. Khách hàng", Dock = DockStyle.Fill };
        customersButton.Click += (_, _) =>
        {
            using var customers = new FormCustomerManagement();
            customers.ShowDialog(this);
        };

        var logoutButton = new Button { Text = "Đăng xuất", Dock = DockStyle.Fill };
        logoutButton.Click += (_, _) => Close();

        actions.Controls.Add(productsButton, 0, 0);
        actions.Controls.Add(customersButton, 0, 1);
        actions.Controls.Add(logoutButton, 0, 2);
        Controls.Add(actions);
    }
}
