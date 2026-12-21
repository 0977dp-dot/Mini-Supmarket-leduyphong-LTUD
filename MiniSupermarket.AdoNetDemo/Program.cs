using System.Data;
using System.Text;
using Microsoft.Data.SqlClient;

Console.OutputEncoding = Encoding.UTF8;
var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
    ?? "Server=localhost;Database=MiniSupermarketDb;Integrated Security=True;TrustServerCertificate=True";

if (args.Length == 0)
{
    Console.WriteLine("Cách dùng: count | list | stock <productId> <quantity> | rollback <productId>");
    return;
}

try
{
    using var connection = new SqlConnection(connectionString);
    connection.Open();
    switch (args[0].ToLowerInvariant())
    {
        case "count":
            CountProducts(connection);
            break;
        case "list":
            ListProducts(connection);
            break;
        case "stock" when args.Length == 3 && int.TryParse(args[1], out int productId)
            && int.TryParse(args[2], out int quantity) && productId > 0 && quantity >= 0:
            UpdateStock(connection, productId, quantity);
            break;
        case "rollback" when args.Length == 2 && int.TryParse(args[1], out int id) && id > 0:
            RollbackDemo(connection, id);
            break;
        default:
            Console.Error.WriteLine("Tham số không hợp lệ.");
            Environment.ExitCode = 1;
            break;
    }
}
catch (SqlException ex)
{
    Console.Error.WriteLine($"Lỗi SQL Server: {ex.Message}");
    Environment.ExitCode = 1;
}

static void CountProducts(SqlConnection connection)
{
    using var command = new SqlCommand("SELECT COUNT(*) FROM dbo.Products", connection);
    int count = Convert.ToInt32(command.ExecuteScalar());
    Console.WriteLine($"Tổng số mặt hàng: {count}");
}

static void ListProducts(SqlConnection connection)
{
    using var command = new SqlCommand(
        "SELECT ProductId, ProductName, SellingPrice, StockQuantity FROM dbo.Products ORDER BY ProductId", connection);
    using var reader = command.ExecuteReader();
    while (reader.Read())
        Console.WriteLine($"{reader.GetInt32(0),4} | {reader.GetString(1),-35} | {reader.GetDecimal(2),10:N0} đ | {reader.GetInt32(3),4}");
}

static void UpdateStock(SqlConnection connection, int productId, int quantity)
{
    using var command = new SqlCommand(
        "UPDATE dbo.Products SET StockQuantity = @Stock WHERE ProductId = @Id", connection);
    command.Parameters.Add("@Stock", SqlDbType.Int).Value = quantity;
    command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
    int affected = command.ExecuteNonQuery();
    Console.WriteLine(affected == 1 ? $"Đã cập nhật tồn kho ID {productId} thành {quantity}." : "Không tìm thấy sản phẩm.");
}

static void RollbackDemo(SqlConnection connection, int productId)
{
    using var transaction = connection.BeginTransaction();
    try
    {
        using var command = new SqlCommand(
            "UPDATE dbo.Products SET StockQuantity = StockQuantity - 1 WHERE ProductId = @Id AND StockQuantity > 0",
            connection, transaction);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = productId;
        if (command.ExecuteNonQuery() != 1)
            throw new InvalidOperationException("Sản phẩm không tồn tại hoặc đã hết hàng.");

        Console.WriteLine("Đã thử trừ 1 đơn vị tồn kho.");
        throw new InvalidOperationException("Mô phỏng lỗi ở bước xử lý tiếp theo.");
    }
    catch (InvalidOperationException ex)
    {
        transaction.Rollback();
        Console.WriteLine($"{ex.Message} Rollback thành công, tồn kho được hoàn trả.");
    }
}
