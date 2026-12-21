#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

partial class FormMainShell
{
    private System.ComponentModel.IContainer? components = null;

    private Panel panelSidebar = null!;
    private Panel panelTopHeader = null!;
    private Panel panelMainContent = null!;
    private Panel panelUserFooter = null!;
    private Label lblLogo = null!;
    private Label lblTitle = null!;
    private Label lblUserInfo = null!;
    private Button btnPOS = null!;
    private Button btnCategory = null!;
    private Button btnProduct = null!;
    private Button btnCustomer = null!;
    private Button btnReports = null!;
    private Button btnUserManage = null!;
    private Button btnLogout = null!;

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
        panelSidebar = new Panel();
        panelUserFooter = new Panel();
        btnLogout = new Button();
        btnUserManage = new Button();
        btnReports = new Button();
        btnCustomer = new Button();
        btnProduct = new Button();
        btnCategory = new Button();
        btnPOS = new Button();
        lblLogo = new Label();
        panelTopHeader = new Panel();
        lblUserInfo = new Label();
        lblTitle = new Label();
        panelMainContent = new Panel();

        panelSidebar.SuspendLayout();
        panelUserFooter.SuspendLayout();
        panelTopHeader.SuspendLayout();
        SuspendLayout();

        // panelSidebar
        panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
        panelSidebar.Controls.Add(btnUserManage);
        panelSidebar.Controls.Add(btnReports);
        panelSidebar.Controls.Add(btnCustomer);
        panelSidebar.Controls.Add(btnProduct);
        panelSidebar.Controls.Add(btnCategory);
        panelSidebar.Controls.Add(btnPOS);
        panelSidebar.Controls.Add(lblLogo);
        panelSidebar.Controls.Add(panelUserFooter);
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Location = new Point(0, 0);
        panelSidebar.Name = "panelSidebar";
        panelSidebar.Size = new Size(230, 720);
        panelSidebar.TabIndex = 0;

        // lblLogo
        lblLogo.Dock = DockStyle.Top;
        lblLogo.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblLogo.ForeColor = Color.White;
        lblLogo.Location = new Point(0, 0);
        lblLogo.Name = "lblLogo";
        lblLogo.Size = new Size(230, 65);
        lblLogo.Text = "🛒 BHX An Phước";
        lblLogo.TextAlign = ContentAlignment.MiddleCenter;

        // Sidebar Buttons
        ConfigureSidebarButton(btnPOS, "🛒 Bán hàng (POS)", 70, btnPOS_Click);
        ConfigureSidebarButton(btnCategory, "📁 Quản lý Danh mục", 118, btnCategory_Click);
        ConfigureSidebarButton(btnProduct, "📦 Quản lý Sản phẩm", 166, btnProduct_Click);
        ConfigureSidebarButton(btnCustomer, "👥 Quản lý Khách hàng", 214, btnCustomer_Click);
        ConfigureSidebarButton(btnReports, "📊 Báo cáo Doanh thu", 262, btnReports_Click);
        ConfigureSidebarButton(btnUserManage, "🛡 Quản trị Tài khoản", 310, btnUserManage_Click);

        // panelUserFooter
        panelUserFooter.Controls.Add(btnLogout);
        panelUserFooter.Dock = DockStyle.Bottom;
        panelUserFooter.Location = new Point(0, 660);
        panelUserFooter.Name = "panelUserFooter";
        panelUserFooter.Size = new Size(230, 60);

        // btnLogout
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        btnLogout.ForeColor = Color.FromArgb(255, 128, 128);
        btnLogout.Name = "btnLogout";
        btnLogout.Text = "🚪 Đăng xuất";
        btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        btnLogout.Padding = new Padding(16, 0, 0, 0);
        btnLogout.Click += btnLogout_Click;

        // panelTopHeader
        panelTopHeader.BackColor = Color.White;
        panelTopHeader.Controls.Add(lblUserInfo);
        panelTopHeader.Controls.Add(lblTitle);
        panelTopHeader.Dock = DockStyle.Top;
        panelTopHeader.Location = new Point(230, 0);
        panelTopHeader.Name = "panelTopHeader";
        panelTopHeader.Size = new Size(1050, 60);

        // lblTitle
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(24, 30, 48);
        lblTitle.Location = new Point(20, 17);
        lblTitle.Name = "lblTitle";
        lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";

        // lblUserInfo
        lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUserInfo.Font = new Font("Segoe UI", 10F);
        lblUserInfo.ForeColor = Color.DimGray;
        lblUserInfo.Location = new Point(660, 20);
        lblUserInfo.Name = "lblUserInfo";
        lblUserInfo.Size = new Size(370, 22);
        lblUserInfo.Text = "Xin chào: ...";
        lblUserInfo.TextAlign = ContentAlignment.MiddleRight;

        // panelMainContent
        panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
        panelMainContent.Dock = DockStyle.Fill;
        panelMainContent.Location = new Point(230, 60);
        panelMainContent.Name = "panelMainContent";
        panelMainContent.Size = new Size(1050, 660);

        // FormMainShell
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1280, 720);
        Controls.Add(panelMainContent);
        Controls.Add(panelTopHeader);
        Controls.Add(panelSidebar);
        Name = "FormMainShell";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Phần mềm Quản lý Bán hàng - Bách hóa Xanh An Phước";
        Load += FormMainShell_Load;

        panelSidebar.ResumeLayout(false);
        panelUserFooter.ResumeLayout(false);
        panelTopHeader.ResumeLayout(false);
        panelTopHeader.PerformLayout();
        ResumeLayout(false);
    }

    private static void ConfigureSidebarButton(Button btn, string text, int top, EventHandler onClick)
    {
        btn.BackColor = Color.FromArgb(24, 30, 48);
        btn.FlatAppearance.BorderSize = 0;
        btn.FlatStyle = FlatStyle.Flat;
        btn.Font = new Font("Segoe UI", 10.5F);
        btn.ForeColor = Color.White;
        btn.Location = new Point(0, top);
        btn.Padding = new Padding(16, 0, 0, 0);
        btn.Size = new Size(230, 45);
        btn.Text = text;
        btn.TextAlign = ContentAlignment.MiddleLeft;
        btn.UseVisualStyleBackColor = false;
        btn.Click += onClick;
    }
}
