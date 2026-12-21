#nullable enable

using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

partial class FormProductManagement
{
    private System.ComponentModel.IContainer? components = null;

    private TextBox txtSearchBarcode = null!;
    private ComboBox cboFilterCategory = null!;
    private Button btnSearch = null!;
    private DataGridView dgvProducts = null!;
    private TextBox txtId = null!;
    private TextBox txtBarcode = null!;
    private TextBox txtProductName = null!;
    private NumericUpDown nudPrice = null!;
    private NumericUpDown nudStock = null!;
    private ComboBox cboCategory = null!;
    private Button btnLoad = null!;
    private Button btnAdd = null!;
    private Button btnUpdate = null!;
    private Button btnDelete = null!;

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
        var panelTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.White, Padding = new Padding(15, 10, 15, 10) };
        var panelLeft = new Panel { Dock = DockStyle.Left, Width = 680, Padding = new Padding(15) };
        var panelRight = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(20) };

        txtSearchBarcode = new TextBox { Location = new Point(15, 14), Width = 240, PlaceholderText = "Tìm theo mã vạch..." };
        cboFilterCategory = new ComboBox { Location = new Point(270, 14), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        btnSearch = new Button { Text = "Tìm kiếm", Location = new Point(505, 12), Size = new Size(100, 28) };
        panelTop.Controls.AddRange(new Control[] { txtSearchBarcode, cboFilterCategory, btnSearch });

        dgvProducts = new DataGridView
        {
            Dock = DockStyle.Fill,
            AllowUserToAddRows = false,
            ReadOnly = true,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };
        dgvProducts.CellClick += dgvProducts_CellClick;
        panelLeft.Controls.Add(dgvProducts);

        int y = 20;
        panelRight.Controls.Add(new Label { Text = "Mã SP:", Location = new Point(20, y), AutoSize = true });
        txtId = new TextBox { Location = new Point(20, y + 22), Width = 310, ReadOnly = true };
        y += 58;

        panelRight.Controls.Add(new Label { Text = "Mã vạch (Barcode):", Location = new Point(20, y), AutoSize = true });
        txtBarcode = new TextBox { Location = new Point(20, y + 22), Width = 310 };
        y += 58;

        panelRight.Controls.Add(new Label { Text = "Tên sản phẩm:", Location = new Point(20, y), AutoSize = true });
        txtProductName = new TextBox { Location = new Point(20, y + 22), Width = 310 };
        y += 58;

        panelRight.Controls.Add(new Label { Text = "Giá bán lẻ:", Location = new Point(20, y), AutoSize = true });
        nudPrice = new NumericUpDown { Location = new Point(20, y + 22), Width = 310, Maximum = 100000000, ThousandsSeparator = true };
        y += 58;

        panelRight.Controls.Add(new Label { Text = "Số lượng tồn kho:", Location = new Point(20, y), AutoSize = true });
        nudStock = new NumericUpDown { Location = new Point(20, y + 22), Width = 310, Maximum = 100000 };
        y += 58;

        panelRight.Controls.Add(new Label { Text = "Nhóm hàng:", Location = new Point(20, y), AutoSize = true });
        cboCategory = new ComboBox { Location = new Point(20, y + 22), Width = 310, DropDownStyle = ComboBoxStyle.DropDownList };
        y += 65;

        btnLoad = new Button { Text = "Tải lại", Location = new Point(20, y), Size = new Size(72, 36) };
        btnAdd = new Button { Text = "Thêm", Location = new Point(98, y), Size = new Size(72, 36), BackColor = Color.FromArgb(25, 135, 84), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnUpdate = new Button { Text = "Sửa", Location = new Point(176, y), Size = new Size(72, 36), BackColor = Color.FromArgb(13, 110, 253), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnDelete = new Button { Text = "Xóa", Location = new Point(254, y), Size = new Size(76, 36), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };

        btnLoad.Click += FormProductManagement_Load;
        btnAdd.Click += btnAdd_Click;
        btnUpdate.Click += btnUpdate_Click;
        btnDelete.Click += btnDelete_Click;

        panelRight.Controls.AddRange(new Control[] { txtId, txtBarcode, txtProductName, nudPrice, nudStock, cboCategory, btnLoad, btnAdd, btnUpdate, btnDelete });

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1050, 660);
        Controls.Add(panelRight);
        Controls.Add(panelLeft);
        Controls.Add(panelTop);
        Name = "FormProductManagement";
        Text = "Quản lý Sản phẩm & Kho hàng";
        Load += FormProductManagement_Load;
    }
}
