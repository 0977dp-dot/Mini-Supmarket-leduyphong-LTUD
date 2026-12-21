using System.Data;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/checkout")]
[Authorize(Roles = "Admin,Cashier")]
public class CheckoutController(AdoDatabase database, ILogger<CheckoutController> logger) : ControllerBase
{
    [HttpPost]
    [HttpPost("/api/orders/checkout")]
    public async Task<IActionResult> ProcessCheckout(CheckoutRequestDto request, CancellationToken cancellationToken)
    {
        var cashier = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(cashier)) return Unauthorized();
        if (!string.IsNullOrWhiteSpace(request.CashierUsername) &&
            !string.Equals(request.CashierUsername, cashier, StringComparison.OrdinalIgnoreCase))
            return Forbid();
        if (request.Items.Select(item => item.ProductId).Distinct().Count() != request.Items.Count)
            return BadRequest(new { message = "Mỗi sản phẩm chỉ được xuất hiện một lần trong giỏ hàng." });

        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            var details = new List<SaleLine>();
            // Khóa và cập nhật sản phẩm theo cùng thứ tự ID để hạn chế deadlock giữa các quầy.
            foreach (var item in request.Items.OrderBy(item => item.ProductId))
            {
                SaleLine line;
                await using (var command = Command(connection, transaction, """
                    SELECT ProductName, SellingPrice, StockQuantity
                    FROM dbo.Products WITH (UPDLOCK, HOLDLOCK)
                    WHERE ProductId = @Id
                    """, Int("@Id", item.ProductId)))
                await using (var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken))
                {
                    if (!await reader.ReadAsync(cancellationToken))
                        throw new CheckoutRejected($"Không tìm thấy sản phẩm ID {item.ProductId}.");

                    int stock = reader.GetInt32(2);
                    if (stock < item.Quantity)
                        throw new CheckoutRejected($"Sản phẩm '{reader.GetString(0)}' không đủ tồn kho (còn {stock}, cần {item.Quantity}).");
                    line = new SaleLine(item.ProductId, item.Quantity, reader.GetDecimal(1));
                }

                await using var deduct = Command(connection, transaction, """
                    UPDATE dbo.Products SET StockQuantity = StockQuantity - @Qty
                    WHERE ProductId = @Id AND StockQuantity >= @Qty
                    """, Int("@Id", item.ProductId), Int("@Qty", item.Quantity));
                if (await deduct.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new CheckoutRejected($"Sản phẩm ID {item.ProductId} không đủ tồn kho.");
                details.Add(line);
            }

            int? customerId = await ResolveCustomerAsync(connection, transaction, request, cancellationToken);
            int totalItems = details.Sum(line => line.Quantity);
            decimal finalAmount = details.Sum(line => line.LineTotal);
            decimal points = customerId.HasValue ? decimal.Truncate(finalAmount / 10000m) : 0m;
            if (points > int.MaxValue || finalAmount > 9999999999999999.99m)
                throw new CheckoutRejected("Giá trị hóa đơn vượt quá giới hạn cho phép.");
            int rewardPoints = (int)points;
            var created = DateTime.Now;
            string orderCode = $"AP-{created:yyyyMMdd}-{Guid.NewGuid():N}";

            int orderId;
            await using (var insert = Command(connection, transaction, """
                INSERT INTO dbo.Orders (OrderCode, CreatedDate, CashierUsername, CustomerId, TotalItems, FinalAmount, RewardPoints)
                OUTPUT INSERTED.OrderId
                VALUES (@Code, @Date, @Cashier, @Customer, @TotalItems, @Amount, @Points)
                """, Text("@Code", SqlDbType.VarChar, 50, orderCode),
                new SqlParameter("@Date", SqlDbType.DateTime) { Value = created },
                Text("@Cashier", SqlDbType.NVarChar, 50, cashier),
                Int("@Customer", customerId), Int("@TotalItems", totalItems),
                Money("@Amount", finalAmount), Int("@Points", rewardPoints)))
            {
                orderId = Convert.ToInt32(await insert.ExecuteScalarAsync(cancellationToken));
            }

            foreach (var line in details)
            {
                await using var insertDetail = Command(connection, transaction, """
                    INSERT INTO dbo.OrderDetails (OrderId, ProductId, Quantity, UnitPrice, LineTotal)
                    VALUES (@Order, @Product, @Qty, @Price, @Total)
                    """, Int("@Order", orderId), Int("@Product", line.ProductId),
                    Int("@Qty", line.Quantity), Money("@Price", line.UnitPrice), Money("@Total", line.LineTotal));
                await insertDetail.ExecuteNonQueryAsync(cancellationToken);
            }

            if (customerId.HasValue && rewardPoints > 0)
            {
                await using var addPoints = Command(connection, transaction, """
                    UPDATE dbo.Customers SET RewardPoints = RewardPoints + @Points
                    WHERE CustomerId = @Customer
                    """, Int("@Points", rewardPoints), Int("@Customer", customerId));
                await addPoints.ExecuteNonQueryAsync(cancellationToken);
            }

            await transaction.CommitAsync(cancellationToken);
            return Ok(new
            {
                success = true,
                message = "Thanh toán hóa đơn POS thành công!",
                orderId, orderCode, totalItems, finalAmount, rewardPointsAdded = rewardPoints
            });
        }
        catch (CheckoutRejected ex)
        {
            await RollbackAsync(transaction);
            return BadRequest(new { success = false, message = "Giao dịch đã được Rollback.", errorDetail = ex.Message });
        }
        catch (SqlException ex)
        {
            await RollbackAsync(transaction);
            logger.LogError(ex, "Checkout SQL transaction failed.");
            return StatusCode(500, new { success = false, message = "Không thể lưu giao dịch thanh toán." });
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
    }

    [HttpDelete("cancel/{orderId:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CancelOrder(int orderId, CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            int? customerId;
            int points;
            await using (var getOrder = Command(connection, transaction, """
                SELECT CustomerId, RewardPoints FROM dbo.Orders WITH (UPDLOCK, HOLDLOCK) WHERE OrderId = @Id
                """, Int("@Id", orderId)))
            await using (var reader = await getOrder.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken))
            {
                if (!await reader.ReadAsync(cancellationToken))
                    throw new CheckoutRejected($"Không tìm thấy hóa đơn #{orderId}.", 404);

                customerId = reader.IsDBNull(0) ? null : reader.GetInt32(0);
                points = reader.GetInt32(1);
            }

            var items = new List<(int ProductId, int Quantity)>();
            await using (var getDetails = Command(connection, transaction, """
                SELECT ProductId, SUM(Quantity) FROM dbo.OrderDetails
                WHERE OrderId = @Id GROUP BY ProductId ORDER BY ProductId
                """, Int("@Id", orderId)))
            await using (var reader = await getDetails.ExecuteReaderAsync(cancellationToken))
            {
                while (await reader.ReadAsync(cancellationToken))
                    items.Add((reader.GetInt32(0), reader.GetInt32(1)));
            }

            foreach (var item in items)
            {
                await using var restore = Command(connection, transaction, """
                    UPDATE dbo.Products SET StockQuantity = StockQuantity + @Qty WHERE ProductId = @Product
                    """, Int("@Qty", item.Quantity), Int("@Product", item.ProductId));
                if (await restore.ExecuteNonQueryAsync(cancellationToken) != 1)
                    throw new CheckoutRejected($"Không tìm thấy sản phẩm ID {item.ProductId} để hoàn kho.");
            }

            if (customerId.HasValue && points > 0)
            {
                await using var deduct = Command(connection, transaction, """
                    UPDATE dbo.Customers SET RewardPoints = CASE
                        WHEN RewardPoints >= @Points THEN RewardPoints - @Points ELSE 0 END
                    WHERE CustomerId = @Customer
                    """, Int("@Points", points), Int("@Customer", customerId));
                await deduct.ExecuteNonQueryAsync(cancellationToken);
            }

            await using var deleteDetails = Command(connection, transaction,
                "DELETE FROM dbo.OrderDetails WHERE OrderId = @Id", Int("@Id", orderId));
            await deleteDetails.ExecuteNonQueryAsync(cancellationToken);
            await using var deleteOrder = Command(connection, transaction,
                "DELETE FROM dbo.Orders WHERE OrderId = @Id", Int("@Id", orderId));
            await deleteOrder.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return Ok(new { success = true, message = $"Đã hủy hóa đơn #{orderId} và hoàn trả tồn kho." });
        }
        catch (CheckoutRejected ex)
        {
            await RollbackAsync(transaction);
            return StatusCode(ex.StatusCode, new { success = false, message = "Hủy hóa đơn đã được Rollback.", errorDetail = ex.Message });
        }
        catch (SqlException ex)
        {
            await RollbackAsync(transaction);
            logger.LogError(ex, "Cancel order {OrderId} SQL transaction failed.", orderId);
            return StatusCode(500, new { success = false, message = "Không thể hủy hóa đơn." });
        }
        catch
        {
            await RollbackAsync(transaction);
            throw;
        }
    }

    private static async Task<int?> ResolveCustomerAsync(SqlConnection connection, SqlTransaction transaction,
        CheckoutRequestDto request, CancellationToken cancellationToken)
    {
        string? phone = string.IsNullOrWhiteSpace(request.CustomerPhone) ? null : request.CustomerPhone.Trim();
        if (request.CustomerId is null && phone is null) return null;

        await using var command = Command(connection, transaction, """
            SELECT CustomerId FROM dbo.Customers WITH (UPDLOCK, HOLDLOCK)
            WHERE (@Id IS NULL OR CustomerId = @Id) AND (@Phone IS NULL OR PhoneNumber = @Phone)
            """, Int("@Id", request.CustomerId), Text("@Phone", SqlDbType.VarChar, 15, phone));
        var value = await command.ExecuteScalarAsync(cancellationToken);
        if (value is not int id) throw new CheckoutRejected("Không tìm thấy khách hàng.");
        return id;
    }

    private static SqlCommand Command(SqlConnection connection, SqlTransaction transaction, string sql,
        params SqlParameter[] parameters)
    {
        var command = new SqlCommand(sql, connection, transaction);
        command.Parameters.AddRange(parameters);
        return command;
    }

    private static SqlParameter Int(string name, int? value) =>
        new(name, SqlDbType.Int) { Value = value.HasValue ? value.Value : DBNull.Value };

    private static SqlParameter Text(string name, SqlDbType type, int size, string? value) =>
        new(name, type, size) { Value = value is null ? DBNull.Value : value };

    private static SqlParameter Money(string name, decimal value) =>
        new(name, SqlDbType.Decimal) { Precision = 18, Scale = 2, Value = value };

    private static async Task RollbackAsync(SqlTransaction transaction)
    {
        if (transaction.Connection is not null) await transaction.RollbackAsync(CancellationToken.None);
    }

    private sealed record SaleLine(int ProductId, int Quantity, decimal UnitPrice)
    {
        public decimal LineTotal => Quantity * UnitPrice;
    }

    private sealed class CheckoutRejected(string message, int statusCode = 400) : Exception(message)
    {
        public int StatusCode { get; } = statusCode;
    }
}
