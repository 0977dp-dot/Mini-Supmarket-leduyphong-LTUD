using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public partial class FormProductManagement : Form
{
    public FormProductManagement()
    {
        InitializeComponent();
    }

    private async void FormProductManagement_Load(object? sender, EventArgs e)
    {
        await LoadCategoriesToComboAsync();
        await LoadProductsAsync();
    }

    private async Task LoadCategoriesToComboAsync()
    {
        try
        {
            var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryItemDto>>("categories");
            cboCategory.DataSource = categories;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi nạp danh mục: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async Task LoadProductsAsync()
    {
        try
        {
            var products = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products");
            dgvProducts.DataSource = products;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Lỗi nạp sản phẩm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            var row = dgvProducts.Rows[e.RowIndex];
            txtId.Text = row.Cells["ProductId"].Value?.ToString();
            txtBarcode.Text = row.Cells["Barcode"].Value?.ToString();
            txtProductName.Text = row.Cells["ProductName"].Value?.ToString();
            nudPrice.Value = Convert.ToDecimal(row.Cells["SellingPrice"].Value ?? row.Cells["Price"].Value ?? 0);
            nudStock.Value = Convert.ToInt32(row.Cells["StockQuantity"].Value ?? 0);
        }
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        var newProd = new
        {
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            SellingPrice = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = (int)(cboCategory.SelectedValue ?? 1)
        };
        var res = await ApiClientService.Client.PostAsJsonAsync("products", newProd);
        if (res.IsSuccessStatusCode)
        {
            MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProductsAsync();
            ClearInputs();
        }
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtId.Text)) return;
        int id = int.Parse(txtId.Text);
        var updateProd = new
        {
            ProductId = id,
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            SellingPrice = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = (int)(cboCategory.SelectedValue ?? 1)
        };
        var res = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", updateProd);
        if (res.IsSuccessStatusCode)
        {
            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            await LoadProductsAsync();
        }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtId.Text)) return;
        int id = int.Parse(txtId.Text);
        if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
        {
            var res = await ApiClientService.Client.DeleteAsync($"products/{id}");
            if (res.IsSuccessStatusCode)
            {
                MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                await LoadProductsAsync();
                ClearInputs();
            }
        }
    }

    private void ClearInputs()
    {
        txtId.Clear();
        txtBarcode.Clear();
        txtProductName.Clear();
        nudPrice.Value = 0;
        nudStock.Value = 0;
    }
}

public class CategoryItemDto
{
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}
