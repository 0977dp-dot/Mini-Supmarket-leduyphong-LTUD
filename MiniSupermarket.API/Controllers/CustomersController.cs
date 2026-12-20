using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = "Admin,Cashier")]
public class CustomersController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var customers = await context.Customers.AsNoTracking()
            .OrderBy(customer => customer.CustomerId)
            .ToListAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.AsNoTracking()
            .SingleOrDefaultAsync(customer => customer.CustomerId == id, cancellationToken);
        return customer is null
            ? NotFound(new { message = "Không tìm thấy khách hàng!" })
            : Ok(customer);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
        }

        var customers = await context.Customers.AsNoTracking()
            .Where(customer => customer.CustomerName.Contains(keyword) || customer.PhoneNumber.Contains(keyword))
            .OrderBy(customer => customer.CustomerId)
            .ToListAsync(cancellationToken);
        return Ok(customers);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Customer request, CancellationToken cancellationToken)
    {
        var customer = new Customer();
        CopyDetails(request, customer);
        context.Customers.Add(customer);
        return await SaveCustomerAsync(customer, isNew: true, cancellationToken);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Customer request, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
        }

        CopyDetails(request, customer);
        return await SaveCustomerAsync(customer, isNew: false, cancellationToken);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var customer = await context.Customers.FindAsync([id], cancellationToken);
        if (customer is null)
        {
            return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
        }

        context.Customers.Remove(customer);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Conflict(new { message = "Không thể xóa khách hàng đã phát sinh đơn hàng." });
        }

        return NoContent();
    }

    private async Task<IActionResult> SaveCustomerAsync(Customer customer, bool isNew, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
        }

        return isNew
            ? CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer)
            : NoContent();
    }

    private static void CopyDetails(Customer source, Customer destination)
    {
        destination.CustomerName = source.CustomerName;
        destination.PhoneNumber = source.PhoneNumber;
        destination.Address = source.Address;
        destination.RewardPoints = source.RewardPoints;
        destination.MembershipRank = source.MembershipRank;
    }
}
