using System;
using System.Net.Http.Json;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormQuickReport : Form
{
    public FormQuickReport()
    {
        InitializeComponent();
    }

    private async void FormQuickReport_Load(object? sender, EventArgs e)
    {
        await LoadReportAsync(null);
    }

    private async void btnRunReport_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync(dtpReportDate.Value);
    }

    private async void btnAllReports_Click(object? sender, EventArgs e)
    {
        await LoadReportAsync(null);
    }

    private async Task LoadReportAsync(DateTime? date)
    {
        btnRunReport.Enabled = false;
        btnAllReports.Enabled = false;
        try
        {
            string filter = date.HasValue
                ? $"?fromDate={date:yyyy-MM-dd}&toDate={date:yyyy-MM-dd}"
                : string.Empty;
            string revenueEndpoint = date.HasValue
                ? $"reports/revenue-by-date-range{filter}"
                : "reports/revenue-by-cashier";

            var revenue = await ApiClientService.Client.GetFromJsonAsync<List<CashierRevenueRow>>(revenueEndpoint) ?? [];
            var products = await ApiClientService.Client.GetFromJsonAsync<List<TopProductRow>>($"reports/top-selling-products{filter}") ?? [];
            if (IsDisposed) return;

            dgvRevenue.DataSource = revenue;
            lblTotalOrders.Text = $"{revenue.Sum(row => row.TotalOrders)} đơn";
            lblTotalRevenue.Text = $"{revenue.Sum(row => row.TotalRevenue):N0} đ";
            lblBestSeller.Text = products.FirstOrDefault()?.ProductName ?? "Chưa có dữ liệu";
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show("Không tải được báo cáo: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnRunReport.Enabled = true;
                btnAllReports.Enabled = true;
            }
        }
    }

    private sealed record CashierRevenueRow(string CashierUsername, int TotalOrders, decimal TotalRevenue, int TotalPointsAwarded);
    private sealed record TopProductRow(int ProductId, string ProductName, long TotalQuantity, decimal TotalRevenue);
}
