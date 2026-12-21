#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

partial class FormUserManagement
{
    private System.ComponentModel.IContainer? components = null;

    private DataGridView dgvUsers = null!;
    private TextBox txtUsername = null!;
    private TextBox txtFullName = null!;
    private TextBox txtPassword = null!;
    private ComboBox cboRole = null!;
    private Button btnAddUser = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        var panelLeft = new Panel { Dock = DockStyle.Left, Width = 680, Padding = new Padding(15) };
        var panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };

        dgvUsers = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };
        panelLeft.Controls.Add(dgvUsers);

        int y = 25;
        panelRight.Controls.Add(new Label { Text = "Tên đăng nhập (Username):", Location = new Point(20, y), AutoSize = true });
        txtUsername = new TextBox { Location = new Point(20, y + 22), Width = 310 };
        y += 60;

        panelRight.Controls.Add(new Label { Text = "Họ và tên nhân viên:", Location = new Point(20, y), AutoSize = true });
        txtFullName = new TextBox { Location = new Point(20, y + 22), Width = 310 };
        y += 60;

        panelRight.Controls.Add(new Label { Text = "Mật khẩu:", Location = new Point(20, y), AutoSize = true });
        txtPassword = new TextBox { Location = new Point(20, y + 22), Width = 310, UseSystemPasswordChar = true };
        y += 60;

        panelRight.Controls.Add(new Label { Text = "Vai trò (Role):", Location = new Point(20, y), AutoSize = true });
        cboRole = new ComboBox { Location = new Point(20, y + 22), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };
        y += 70;

        btnAddUser = new Button
        {
            Text = "Tạo tài khoản mới",
            Location = new Point(20, y),
            Size = new Size(310, 42),
            BackColor = Color.FromArgb(41, 100, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
        };
        btnAddUser.FlatAppearance.BorderSize = 0;
        btnAddUser.Click += btnAddUser_Click;

        panelRight.Controls.AddRange(new Control[] { txtUsername, txtFullName, txtPassword, cboRole, btnAddUser });

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1050, 660);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Name = "FormUserManagement";
        Text = "Quản trị Tài khoản & Phân quyền";
        Load += FormUserManagement_Load;
    }
}
