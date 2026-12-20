using System;
using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormMainShell : Form
{
    private Form? _activeForm = null;

    public FormMainShell()
    {
        InitializeComponent();
    }

    private void FormMainShell_Load(object? sender, EventArgs e)
    {
        lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
        ApplyRolePermissions(SessionManager.CurrentRole);
        OpenDefaultScreenByRole(SessionManager.CurrentRole);
    }

    private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
    {
        if (_activeForm != null)
        {
            _activeForm.Close();
        }

        HighlightActiveButton(senderButton);
        _activeForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;

        panelMainContent.Controls.Clear();
        panelMainContent.Controls.Add(childForm);
        panelMainContent.Tag = childForm;
        lblTitle.Text = screenTitle;

        childForm.BringToFront();
        childForm.Show();
    }

    private void HighlightActiveButton(Button activeButton)
    {
        foreach (Control ctrl in panelSidebar.Controls)
        {
            if (ctrl is Button btn && btn != btnLogout)
            {
                btn.BackColor = Color.FromArgb(24, 30, 48);
            }
        }
        activeButton.BackColor = Color.FromArgb(41, 100, 180);
    }

    private void ApplyRolePermissions(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                btnPOS.Visible = true;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                btnCustomer.Visible = true;
                btnReports.Visible = true;
                btnUserManage.Visible = true;
                break;

            case "CASHIER":
                btnPOS.Visible = true;
                btnCustomer.Visible = true;
                btnCategory.Visible = false;
                btnProduct.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                break;

            case "WAREHOUSE":
                btnPOS.Visible = false;
                btnCustomer.Visible = false;
                btnReports.Visible = false;
                btnUserManage.Visible = false;
                btnCategory.Visible = true;
                btnProduct.Visible = true;
                break;

            default:
                MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                break;
        }
    }

    private void OpenDefaultScreenByRole(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
                break;
            case "WAREHOUSE":
                OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
                break;
            case "CASHIER":
                OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
                break;
        }
    }

    private bool HasAllowedRole(params string[] roles)
    {
        return roles.Any(role => string.Equals(SessionManager.CurrentRole, role, StringComparison.OrdinalIgnoreCase));
    }

    private void DenyAction()
    {
        MessageBox.Show("Bạn không có quyền thực hiện thao tác này!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
    }

    private void btnCategory_Click(object? sender, EventArgs e)
    {
        if (!HasAllowedRole("Admin", "Warehouse"))
        {
            DenyAction();
            return;
        }
        OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
    }

    private void btnPOS_Click(object? sender, EventArgs e)
    {
        if (!HasAllowedRole("Admin", "Cashier"))
        {
            DenyAction();
            return;
        }
        OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
    }

    private void btnProduct_Click(object? sender, EventArgs e)
    {
        if (!HasAllowedRole("Admin", "Warehouse"))
        {
            DenyAction();
            return;
        }
        OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
    }

    private void btnCustomer_Click(object? sender, EventArgs e)
    {
        if (!HasAllowedRole("Admin", "Cashier"))
        {
            DenyAction();
            return;
        }
        OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
    }

    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
    }

    private void btnUserManage_Click(object? sender, EventArgs e)
    {
        if (!HasAllowedRole("Admin"))
        {
            DenyAction();
            return;
        }
        OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm == DialogResult.Yes)
        {
            SessionManager.JwtToken = string.Empty;
            SessionManager.CurrentUsername = string.Empty;
            SessionManager.CurrentRole = string.Empty;
            Hide();
            Close();
        }
    }
}
