using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormPOS : Form
{
    private readonly List<CartItemDto> _cart = new();
    private List<ProductDto> _products = new();

    public FormPOS()
    {
        InitializeComponent();
        SetupCartGrid();
        SetupProductGrid();
    }

    private void SetupProductGrid()
    {
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Barcode), HeaderText = "Mã vạch", Width = 115 });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductName), HeaderText = "Tên sản phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.DisplayPrice), HeaderText = "Giá bán", Width = 95, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
        dgvProducts.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.StockQuantity), HeaderText = "Tồn kho", Width = 70 });
    }

    private async void FormPOS_Load(object? sender, EventArgs e)
    {
        await LoadProductsAsync();
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("ado-products/disconnected-cache");
            if (IsDisposed) return;

            _products = products ?? new List<ProductDto>();
            DisplayProducts();
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                MessageBox.Show("Không thể tải danh sách sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DisplayProducts()
    {
        string keyword = txtProductSearch.Text.Trim();
        var matchingProducts = _products.Where(product =>
            product.ProductName.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
            product.Barcode.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        dgvProducts.DataSource = matchingProducts;
        btnAddProduct.Enabled = matchingProducts.Count > 0;
    }

    private void txtProductSearch_TextChanged(object? sender, EventArgs e)
    {
        DisplayProducts();
    }

    private void btnAddProduct_Click(object? sender, EventArgs e)
    {
        if (dgvProducts.CurrentRow?.DataBoundItem is ProductDto product)
            AddProductToCart(product);
    }

    private void dgvProducts_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && dgvProducts.Rows[e.RowIndex].DataBoundItem is ProductDto product)
            AddProductToCart(product);
    }

    private void SetupCartGrid()
    {
        dgvCart.AutoGenerateColumns = false;
        dgvCart.Columns.Clear();
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 70 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120 });
    }

    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && !string.IsNullOrWhiteSpace(txtBarcode.Text))
        {
            e.SuppressKeyPress = true;
            string barcode = txtBarcode.Text.Trim();
            txtBarcode.Clear();
            await AddProductToCartByBarcodeAsync(barcode);
        }
    }

    private async Task AddProductToCartByBarcodeAsync(string barcode)
    {
        try
        {
            var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"ado-products/barcode/{Uri.EscapeDataString(barcode)}");
            if (product == null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!IsDisposed) AddProductToCart(product);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi kết nối máy chủ: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void AddProductToCart(ProductDto product)
    {
        var existingItem = _cart.FirstOrDefault(item => item.ProductId == product.ProductId);
        int quantity = existingItem?.Quantity ?? 0;
        if (quantity >= product.StockQuantity)
        {
            MessageBox.Show("Số lượng sản phẩm trong kho không đủ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (existingItem is not null)
        {
            existingItem.Quantity++;
        }
        else
        {
            _cart.Add(new CartItemDto
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                UnitPrice = product.DisplayPrice,
                Quantity = 1
            });
        }

        UpdateCartDisplay();
    }

    private void UpdateCartDisplay()
    {
        dgvCart.DataSource = null;
        dgvCart.DataSource = _cart;
        decimal total = _cart.Sum(x => x.TotalPrice);
        lblTotalAmount.Text = $"{total:N0} đ";
        CalculateChange();
    }

    private void txtCashReceived_TextChanged(object? sender, EventArgs e)
    {
        CalculateChange();
    }

    private void CalculateChange()
    {
        decimal total = _cart.Sum(x => x.TotalPrice);
        if (decimal.TryParse(txtCashReceived.Text, out decimal cashReceived))
        {
            decimal change = cashReceived - total;
            lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
            lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
        }
        else
        {
            lblChange.Text = "0 đ";
            lblChange.ForeColor = Color.Black;
        }
    }

    private async void btnCheckout_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        decimal total = _cart.Sum(item => item.TotalPrice);
        if (!decimal.TryParse(txtCashReceived.Text, out decimal cash) || cash < total)
        {
            MessageBox.Show("Vui lòng nhập đủ tiền khách đưa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var orderRequest = new
        {
            CashierUsername = SessionManager.CurrentUsername,
            CustomerPhone = txtCustomerPhone.Text.Trim(),
            Items = _cart.Select(i => new { i.ProductId, i.Quantity, i.UnitPrice }).ToList()
        };

        btnCheckout.Enabled = false;
        try
        {
            using var response = await ApiClientService.Client.PostAsJsonAsync("checkout", orderRequest);
            if (!await ApiClientService.ConfirmSuccessAsync(response, "Thanh toán thất bại từ máy chủ!")) return;

            var receipt = await response.Content.ReadFromJsonAsync<CheckoutReceipt>();
            _cart.Clear();
            UpdateCartDisplay();
            txtCashReceived.Clear();
            txtCustomerPhone.Clear();
            lblCustomerName.Text = "Khách vãng lai";
            await LoadProductsAsync();
            MessageBox.Show($"Thanh toán thành công. Mã hóa đơn: {receipt?.OrderCode}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { btnCheckout.Enabled = true; }
    }

    private void btnClearCart_Click(object? sender, EventArgs e)
    {
        _cart.Clear();
        UpdateCartDisplay();
        txtCashReceived.Clear();
    }

    private sealed record CheckoutReceipt(string OrderCode);
}

public class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
}

public class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal SellingPrice { get; set; }
    public decimal DisplayPrice => SellingPrice > 0 ? SellingPrice : Price;
    public int StockQuantity { get; set; }
}
