using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier")]
public class OrdersController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Order>>> GetAll(CancellationToken cancellationToken)
    {
        var orders = await db.Orders.AsNoTracking()
            .OrderByDescending(order => order.CreatedDate)
            .ToListAsync(cancellationToken);
        return Ok(orders);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await db.Orders.AsNoTracking()
            .Include(candidate => candidate.OrderDetails)
            .SingleOrDefaultAsync(candidate => candidate.OrderId == id, cancellationToken);
        return order is null ? NotFound() : Ok(order);
    }

    [HttpPost("checkout")]
    public async Task<ActionResult<Order>> Checkout(
        [FromBody] CheckoutRequest request,
        CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0 || request.Items.Count > 100)
        {
            return BadRequest(new { message = "Giỏ hàng phải có từ 1 đến 100 sản phẩm." });
        }

        if (request.Items.GroupBy(item => item.ProductId).Any(group => group.Count() > 1))
        {
            return BadRequest(new { message = "Mỗi sản phẩm chỉ được xuất hiện một lần trong giỏ hàng." });
        }

        var cashierUsername = User.FindFirstValue(ClaimTypes.Name);
        if (string.IsNullOrWhiteSpace(cashierUsername))
        {
            return Unauthorized();
        }

        var customerPhone = request.CustomerPhone?.Trim();
        Customer? customer = null;
        if (!string.IsNullOrEmpty(customerPhone))
        {
            customer = await db.Customers.SingleOrDefaultAsync(
                candidate => candidate.PhoneNumber == customerPhone,
                cancellationToken);
            if (customer is null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng theo số điện thoại." });
            }
        }

        var requestedItems = request.Items.ToDictionary(item => item.ProductId, item => item.Quantity);
        var products = await db.Products.AsNoTracking()
            .Where(product => requestedItems.Keys.Contains(product.ProductId))
            .ToDictionaryAsync(product => product.ProductId, cancellationToken);
        if (products.Count != requestedItems.Count)
        {
            return BadRequest(new { message = "Giỏ hàng chứa sản phẩm không tồn tại." });
        }

        var orderTime = DateTime.Now;
        var totalItems = requestedItems.Values.Sum();
        var finalAmount = requestedItems.Sum(item => products[item.Key].Price * item.Value);
        var rewardPoints = (int)(finalAmount / 10000m);
        var order = new Order
        {
            OrderCode = $"AP-{orderTime:yyyyMMddHHmmssfff}-{Guid.NewGuid().ToString("N")[..6]}",
            CreatedDate = orderTime,
            CashierUsername = cashierUsername,
            CustomerId = customer?.CustomerId,
            TotalItems = totalItems,
            FinalAmount = finalAmount,
            RewardPoints = rewardPoints
        };

        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        foreach (var item in requestedItems)
        {
            var updatedRows = await db.Products
                .Where(product => product.ProductId == item.Key && product.StockQuantity >= item.Value)
                .ExecuteUpdateAsync(
                    setters => setters.SetProperty(product => product.StockQuantity, product => product.StockQuantity - item.Value),
                    cancellationToken);
            if (updatedRows == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                return Conflict(new { message = $"Tồn kho không đủ cho sản phẩm {products[item.Key].ProductName}." });
            }

            var product = products[item.Key];
            order.OrderDetails.Add(new OrderDetail
            {
                ProductId = product.ProductId,
                Quantity = item.Value,
                UnitPrice = product.Price,
                LineTotal = product.Price * item.Value
            });
        }

        if (customer is not null)
        {
            customer.RewardPoints += rewardPoints;
        }

        db.Orders.Add(order);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
    }
}

public sealed class CheckoutItemRequest
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, 1000)]
    public int Quantity { get; init; }
}

public sealed class CheckoutRequest
{
    [StringLength(15)]
    public string? CustomerPhone { get; init; }

    [Required, MinLength(1), MaxLength(100)]
    public List<CheckoutItemRequest> Items { get; init; } = [];
}
