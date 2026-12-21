using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/ado-products")]
[Authorize]
public class AdoProductController(AdoDatabase database) : ControllerBase
{
    private const string ProductColumns = "ProductId, Barcode, ProductName, SellingPrice, StockQuantity, CategoryId";

    [HttpGet("count")]
    public async Task<IActionResult> Count(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Products", connection);
        int total = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
        return Ok(new { total });
    }

    [HttpPut("{id:int}/stock")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> UpdateStock(int id, StockUpdateRequest request, CancellationToken cancellationToken)
    {
        if (request.StockQuantity < 0)
            return BadRequest(new { message = "Tồn kho không thể âm." });

        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            "UPDATE dbo.Products SET StockQuantity = @Stock WHERE ProductId = @Id", connection);
        command.Parameters.Add("@Stock", SqlDbType.Int).Value = request.StockQuantity;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        int affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return affected == 0 ? NotFound() : Ok(new { affected, stockQuantity = request.StockQuantity });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand($"SELECT {ProductColumns} FROM dbo.Products ORDER BY ProductId", connection);
        return Ok(await ReadProductsAsync(command, cancellationToken));
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(barcode) || barcode.Length > 50)
            return BadRequest(new { message = "Mã vạch không hợp lệ." });

        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            $"SELECT {ProductColumns} FROM dbo.Products WHERE Barcode = @Barcode", connection);
        command.Parameters.Add("@Barcode", SqlDbType.VarChar, 50).Value = barcode;
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        return await reader.ReadAsync(cancellationToken)
            ? Ok(ReadProduct(reader))
            : NotFound(new { message = "Không tìm thấy sản phẩm theo mã vạch." });
    }

    [HttpGet("filter-stock")]
    public async Task<IActionResult> FilterStock([FromQuery] int minStock = 50, CancellationToken cancellationToken = default)
    {
        if (minStock < 0) return BadRequest(new { message = "Ngưỡng tồn kho không thể âm." });
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand(
            $"SELECT {ProductColumns} FROM dbo.Products WHERE StockQuantity < @MinStock ORDER BY StockQuantity, ProductId", connection);
        command.Parameters.Add("@MinStock", SqlDbType.Int).Value = minStock;
        return Ok(await ReadProductsAsync(command, cancellationToken));
    }

    [HttpGet("disconnected-cache")]
    public async Task<IActionResult> GetCache(CancellationToken cancellationToken)
    {
        var table = new DataTable();
        await using (var connection = await database.OpenAsync(cancellationToken))
        using (var adapter = new SqlDataAdapter($"SELECT {ProductColumns} FROM dbo.Products ORDER BY ProductId", connection))
        {
            adapter.Fill(table);
        }

        // Dữ liệu vẫn đọc được khi kết nối đã đóng (Disconnected Mode).
        return Ok(table.AsEnumerable().Select(row => new ProductLookupDto(
            row.Field<int>("ProductId"), row.Field<string>("Barcode")!,
            row.Field<string>("ProductName")!, row.Field<decimal>("SellingPrice"),
            row.Field<int>("StockQuantity"), row.Field<int>("CategoryId"))).ToList());
    }

    [HttpGet("category-counts")]
    public async Task<IActionResult> GetCategoryCounts(CancellationToken cancellationToken)
    {
        var table = new DataTable();
        await using (var connection = await database.OpenAsync(cancellationToken))
        using (var adapter = new SqlDataAdapter(
            "SELECT CategoryId, COUNT(*) AS Total FROM dbo.Products GROUP BY CategoryId ORDER BY CategoryId", connection))
        {
            adapter.Fill(table);
        }

        return Ok(table.AsEnumerable().Select(row => new
        {
            categoryId = row.Field<int>("CategoryId"),
            total = row.Field<int>("Total")
        }).ToList());
    }

    [HttpPost("rollback-demo/{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> RollbackDemo(int id, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using var command = new SqlCommand(
                "UPDATE dbo.Products SET StockQuantity = StockQuantity - 1 WHERE ProductId = @Id AND StockQuantity > 0",
                connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
            if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return BadRequest(new { message = "Sản phẩm không tồn tại hoặc đã hết kho." });
            }
            // Mô phỏng lỗi ở thao tác tiếp theo, hoàn tác phần trừ kho đã chạy.
            await transaction.RollbackAsync(cancellationToken);
            return Ok(new { success = true, message = "Đã thử trừ kho và rollback thành công." });
        }
        catch
        {
            if (transaction.Connection is not null)
                await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static ProductLookupDto ReadProduct(SqlDataReader reader) => new(
        reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
        reader.GetDecimal(3), reader.GetInt32(4), reader.GetInt32(5));

    private static async Task<List<ProductLookupDto>> ReadProductsAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var result = new List<ProductLookupDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken)) result.Add(ReadProduct(reader));
        return result;
    }
}

public sealed record ProductLookupDto(int ProductId, string Barcode, string ProductName, decimal Price,
    int StockQuantity, int CategoryId)
{
    public decimal SellingPrice => Price;
}

public sealed record StockUpdateRequest(int StockQuantity);
