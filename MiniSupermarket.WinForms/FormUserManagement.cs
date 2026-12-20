using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormUserManagement : Form
{
    public FormUserManagement()
    {
        InitializeComponent();
        cboRole.Items.AddRange(new object[] { "Admin", "Cashier", "Warehouse" });
        cboRole.SelectedIndex = 1;
    }

    private async void FormUserManagement_Load(object? sender, EventArgs e)
    {
        await LoadUsersAsync();
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var users = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users");
            dgvUsers.DataSource = users;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi lấy danh sách tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void btnAddUser_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        {
            MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var newUser = new
        {
            Username = txtUsername.Text.Trim(),
            Password = txtPassword.Text.Trim(),
            FullName = txtFullName.Text.Trim(),
            Role = cboRole.SelectedItem?.ToString() ?? "Cashier"
        };

        var res = await ApiClientService.Client.PostAsJsonAsync("users", newUser);
        if (res.IsSuccessStatusCode)
        {
            MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadUsersAsync();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
        }
        else
        {
            MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

public class UserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
