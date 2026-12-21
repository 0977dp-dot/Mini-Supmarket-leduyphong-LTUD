using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = "Admin")]
public class ReportsController(AdoDatabase database) : ControllerBase
{
    [HttpGet("revenue-by-cashier")]
    public async Task<IActionResult> GetRevenueByCashier(CancellationToken cancellationToken)
    {
        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("dbo.sp_GetRevenueByCashier", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        return Ok(await ReadRevenueAsync(command, cancellationToken));
    }

    [HttpGet("revenue-by-date-range")]
    public async Task<IActionResult> GetRevenueByDateRange(
        [FromQuery] DateOnly fromDate, [FromQuery] DateOnly toDate, CancellationToken cancellationToken)
    {
        if (toDate < fromDate || toDate == DateOnly.MaxValue)
            return BadRequest(new { message = "Khoảng ngày không hợp lệ." });

        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("dbo.sp_GetRevenueByDateRange", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        AddDates(command, fromDate, toDate);
        return Ok(await ReadRevenueAsync(command, cancellationToken));
    }

    [HttpGet("top-selling-products")]
    [HttpGet("top-5-selling-products")]
    public async Task<IActionResult> GetTopSellingProducts(
        [FromQuery] DateOnly? fromDate, [FromQuery] DateOnly? toDate, CancellationToken cancellationToken)
    {
        if (fromDate.HasValue != toDate.HasValue ||
            (fromDate.HasValue && (toDate < fromDate || toDate == DateOnly.MaxValue)))
            return BadRequest(new { message = "Khoảng ngày không hợp lệ." });

        await using var connection = await database.OpenAsync(cancellationToken);
        await using var command = new SqlCommand("dbo.sp_GetTop5SellingProducts", connection)
        {
            CommandType = CommandType.StoredProcedure
        };
        if (fromDate.HasValue) AddDates(command, fromDate.Value, toDate!.Value);

        var products = new List<SellingProductDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            products.Add(new SellingProductDto(reader.GetInt32(0), reader.GetString(1), reader.GetInt64(2), reader.GetDecimal(3)));
        return Ok(products);
    }

    private static async Task<List<CashierRevenueDto>> ReadRevenueAsync(SqlCommand command, CancellationToken cancellationToken)
    {
        var rows = new List<CashierRevenueDto>();
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rows.Add(new CashierRevenueDto(reader.GetString(0), reader.GetInt32(1), reader.GetDecimal(2), reader.GetInt32(3)));
        return rows;
    }

    private static void AddDates(SqlCommand command, DateOnly fromDate, DateOnly toDate)
    {
        command.Parameters.Add("@FromDate", SqlDbType.DateTime2).Value = fromDate.ToDateTime(TimeOnly.MinValue);
        command.Parameters.Add("@ToDate", SqlDbType.DateTime2).Value = toDate.AddDays(1).ToDateTime(TimeOnly.MinValue);
    }
}
