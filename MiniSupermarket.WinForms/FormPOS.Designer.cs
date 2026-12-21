#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

partial class FormPOS
{
    private System.ComponentModel.IContainer? components = null;

    private TextBox txtBarcode = null!;
    private TextBox txtProductSearch = null!;
    private DataGridView dgvProducts = null!;
    private Button btnAddProduct = null!;
    private DataGridView dgvCart = null!;
    private TextBox txtCustomerPhone = null!;
    private Label lblCustomerName = null!;
    private Label lblTotalAmount = null!;
    private TextBox txtCashReceived = null!;
    private Label lblChange = null!;
    private Button btnCheckout = null!;
    private Button btnClearCart = null!;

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
        var panelLeft = new TableLayoutPanel
        {
            Dock = DockStyle.Left,
            Width = 660,
            Padding = new Padding(15),
            ColumnCount = 1,
            RowCount = 7
        };
        panelLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 48));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        panelLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 52));
        var panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };

        var lblBarcode = new Label { Text = "Quét mã vạch (Enter):", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        txtBarcode = new TextBox { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 12F) };
        txtBarcode.KeyDown += txtBarcode_KeyDown;

        var lblProducts = new Label { Text = "Sản phẩm đang bán", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        var productActions = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
        productActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        productActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145));
        txtProductSearch = new TextBox { Dock = DockStyle.Fill, PlaceholderText = "Tìm tên hoặc mã vạch..." };
        txtProductSearch.TextChanged += txtProductSearch_TextChanged;
        btnAddProduct = new Button { Text = "Thêm vào giỏ", Dock = DockStyle.Fill, Enabled = false };
        btnAddProduct.Click += btnAddProduct_Click;
        productActions.Controls.Add(txtProductSearch, 0, 0);
        productActions.Controls.Add(btnAddProduct, 1, 0);

        dgvProducts = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            AutoGenerateColumns = false,
            ReadOnly = true,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };
        dgvProducts.CellDoubleClick += dgvProducts_CellDoubleClick;
        var lblCart = new Label { Text = "Giỏ hàng", AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

        dgvCart = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };

        panelLeft.Controls.Add(lblBarcode, 0, 0);
        panelLeft.Controls.Add(txtBarcode, 0, 1);
        panelLeft.Controls.Add(lblProducts, 0, 2);
        panelLeft.Controls.Add(productActions, 0, 3);
        panelLeft.Controls.Add(dgvProducts, 0, 4);
        panelLeft.Controls.Add(lblCart, 0, 5);
        panelLeft.Controls.Add(dgvCart, 0, 6);

        var lblPhone = new Label { Text = "SĐT Khách hàng:", Location = new Point(20, 20), AutoSize = true, Font = new Font("Segoe UI", 10F) };
        txtCustomerPhone = new TextBox { Location = new Point(20, 45), Width = 330, Font = new Font("Segoe UI", 11F) };
        lblCustomerName = new Label { Text = "Khách vãng lai", Location = new Point(20, 80), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Italic), ForeColor = Color.DimGray };

        var lblTotalTitle = new Label { Text = "TỔNG TIỀN THANH TOÁN:", Location = new Point(20, 130), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
        lblTotalAmount = new Label { Text = "0 đ", Location = new Point(20, 155), AutoSize = true, Font = new Font("Segoe UI", 22F, FontStyle.Bold), ForeColor = Color.FromArgb(0, 120, 60) };

        var lblCashTitle = new Label { Text = "Tiền khách đưa:", Location = new Point(20, 220), AutoSize = true, Font = new Font("Segoe UI", 10F) };
        txtCashReceived = new TextBox { Location = new Point(20, 245), Width = 330, Font = new Font("Segoe UI", 12F) };
        txtCashReceived.TextChanged += txtCashReceived_TextChanged;

        var lblChangeTitle = new Label { Text = "Tiền thừa trả khách:", Location = new Point(20, 295), AutoSize = true, Font = new Font("Segoe UI", 10F) };
        lblChange = new Label { Text = "0 đ", Location = new Point(20, 320), AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold) };

        btnCheckout = new Button
        {
            Text = "THANH TOÁN (F9)",
            Location = new Point(20, 380),
            Size = new Size(330, 50),
            BackColor = Color.FromArgb(25, 135, 84),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 12F, FontStyle.Bold)
        };
        btnCheckout.FlatAppearance.BorderSize = 0;
        btnCheckout.Click += btnCheckout_Click;

        btnClearCart = new Button
        {
            Text = "HỦY GIỎ HÀNG",
            Location = new Point(20, 445),
            Size = new Size(330, 42),
            BackColor = Color.FromArgb(220, 53, 69),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 10.5F, FontStyle.Bold)
        };
        btnClearCart.FlatAppearance.BorderSize = 0;
        btnClearCart.Click += btnClearCart_Click;

        panelRight.Controls.AddRange(new Control[] { lblPhone, txtCustomerPhone, lblCustomerName, lblTotalTitle, lblTotalAmount, lblCashTitle, txtCashReceived, lblChangeTitle, lblChange, btnCheckout, btnClearCart });

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1050, 660);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Name = "FormPOS";
        Text = "Bán hàng POS - Bách hóa Xanh An Phước";
        Load += FormPOS_Load;
    }
}
