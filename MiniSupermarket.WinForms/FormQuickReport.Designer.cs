#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

partial class FormQuickReport
{
    private System.ComponentModel.IContainer? components = null;

    private DateTimePicker dtpReportDate = null!;
    private Button btnRunReport = null!;
    private Button btnAllReports = null!;
    private DataGridView dgvRevenue = null!;
    private Label lblTotalOrders = null!;
    private Label lblTotalRevenue = null!;
    private Label lblBestSeller = null!;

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
        var panelTop = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Color.White, Padding = new Padding(20) };
        var lblDate = new Label { Text = "Chọn ngày báo cáo:", Location = new Point(20, 24), AutoSize = true, Font = new Font("Segoe UI", 10.5F, FontStyle.Bold) };
        dtpReportDate = new DateTimePicker { Location = new Point(175, 20), Width = 220, Format = DateTimePickerFormat.Short, Font = new Font("Segoe UI", 10.5F) };
        btnRunReport = new Button
        {
            Text = "Xem báo cáo",
            Location = new Point(415, 18),
            Size = new Size(140, 34),
            BackColor = Color.FromArgb(41, 100, 180),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10F, FontStyle.Bold)
        };
        btnRunReport.FlatAppearance.BorderSize = 0;
        btnRunReport.Click += btnRunReport_Click;
        btnAllReports = new Button { Text = "Tất cả", Location = new Point(565, 18), Size = new Size(110, 34) };
        btnAllReports.Click += btnAllReports_Click;
        panelTop.Controls.AddRange(new Control[] { lblDate, dtpReportDate, btnRunReport, btnAllReports });

        var cardOrders = CreateKpiCard("TỔNG SỐ HÓA ĐƠN", "0", Color.FromArgb(13, 110, 253), new Point(30, 110), out lblTotalOrders);
        var cardRevenue = CreateKpiCard("TỔNG DOANH THU", "0 đ", Color.FromArgb(25, 135, 84), new Point(365, 110), out lblTotalRevenue);
        var cardBest = CreateKpiCard("MẶT HÀNG BÁN CHẠY NHẤT", "Chưa có dữ liệu", Color.FromArgb(255, 140, 0), new Point(700, 110), out lblBestSeller);

        dgvRevenue = new DataGridView
        {
            Location = new Point(30, 285),
            Size = new Size(980, 345),
            Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoGenerateColumns = false,
            RowHeadersVisible = false,
            BackgroundColor = Color.White
        };
        dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "CashierUsername", HeaderText = "Thu ngân", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalOrders", HeaderText = "Số hóa đơn", Width = 160 });
        dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalRevenue", HeaderText = "Doanh thu (VNĐ)", Width = 220, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        dgvRevenue.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPointsAwarded", HeaderText = "Điểm thưởng", Width = 160 });

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1050, 660);
        BackColor = Color.FromArgb(244, 245, 247);
        Controls.AddRange(new Control[] { dgvRevenue, cardOrders, cardRevenue, cardBest, panelTop });
        Name = "FormQuickReport";
        Text = "Báo cáo Doanh thu nhanh - Bách hóa Xanh An Phước";
        Load += FormQuickReport_Load;
    }

    private static Panel CreateKpiCard(string title, string defaultValue, Color bgColor, Point location, out Label valueLabel)
    {
        var card = new Panel { Location = location, Size = new Size(310, 150), BackColor = bgColor, Padding = new Padding(15) };
        var lblTitle = new Label { Text = title, Dock = DockStyle.Top, Height = 30, ForeColor = Color.White, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        valueLabel = new Label { Text = defaultValue, Dock = DockStyle.Fill, ForeColor = Color.White, Font = new Font("Segoe UI", 18F, FontStyle.Bold), TextAlign = ContentAlignment.MiddleLeft };
        card.Controls.Add(valueLabel);
        card.Controls.Add(lblTitle);
        return card;
    }
}
