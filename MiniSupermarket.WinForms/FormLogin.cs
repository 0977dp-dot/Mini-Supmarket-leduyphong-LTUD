namespace MiniSupermarket.WinForms;

public sealed class FormLogin : Form
{
    private readonly TextBox txtUser = new() { Dock = DockStyle.Fill };
    private readonly TextBox txtPass = new() { Dock = DockStyle.Fill, UseSystemPasswordChar = true };
    private readonly Button btnLogin = new() { Text = "Đăng nhập hệ thống", Dock = DockStyle.Fill };

    public FormLogin()
    {
        Text = "MiniSupermarket - Đăng nhập";
        ClientSize = new Size(380, 175);
        AutoScaleMode = AutoScaleMode.Font;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var fields = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(18),
            ColumnCount = 2,
            RowCount = 3
        };
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        fields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        fields.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));
        fields.Controls.Add(new Label { Text = "Tài khoản", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        fields.Controls.Add(txtUser, 1, 0);
        fields.Controls.Add(new Label { Text = "Mật khẩu", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        fields.Controls.Add(txtPass, 1, 1);
        fields.Controls.Add(btnLogin, 1, 2);
        Controls.Add(fields);
        AcceptButton = btnLogin;
        btnLogin.Click += Login_Click;
    }

    private async void Login_Click(object? sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text;
        if (username.Length == 0 || string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show(this, "Vui lòng nhập đầy đủ tài khoản và mật khẩu.", Text,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (!await ApiClientService.LoginAsync(username, password))
            {
                MessageBox.Show(this, "Sai tài khoản hoặc mật khẩu.", Text,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtPass.Clear();
            using var mainForm = new FormCategoryManagement();
            Hide();
            mainForm.ShowDialog();
            Show();
            txtPass.Focus();
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, ex.Message, "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SessionManager.Clear();
            btnLogin.Enabled = true;
        }
    }
}
