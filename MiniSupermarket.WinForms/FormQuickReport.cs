using System;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormQuickReport : Form
{
    public FormQuickReport()
    {
        InitializeComponent();
    }

    private void btnRunReport_Click(object? sender, EventArgs e)
    {
        // Dữ liệu minh họa cho Buổi 4 (Buổi 5 sẽ kết nối Stored Procedure & SqlDataReader)
        lblTotalOrders.Text = "15 đơn";
        lblTotalRevenue.Text = "1,654,500 đ";
        lblBestSeller.Text = "Bia Tiger Bạc Lon 330ml";
    }
}
