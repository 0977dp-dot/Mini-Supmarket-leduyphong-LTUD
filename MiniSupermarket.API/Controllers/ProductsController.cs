using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProductsController(SupermarketDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var products = await db.Products.AsNoTracking()
            .OrderBy(product => product.ProductId)
            .Select(product => ToResponse(product))
            .ToListAsync(cancellationToken);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking()
            .Where(candidate => candidate.ProductId == id)
            .Select(candidate => ToResponse(candidate))
            .SingleOrDefaultAsync(cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpGet("barcode/{barcode}")]
    public async Task<ActionResult<ProductResponse>> GetByBarcode(string barcode, CancellationToken cancellationToken)
    {
        var product = await db.Products.AsNoTracking()
            .Where(candidate => candidate.Barcode == barcode)
            .Select(candidate => ToResponse(candidate))
            .SingleOrDefaultAsync(cancellationToken);
        return product is null ? NotFound() : Ok(product);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<ActionResult<ProductResponse>> Create(
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        if ((request.SellingPrice ?? request.Price) is not decimal price || price <= 0)
        {
            return BadRequest(new { message = "Giá bán phải lớn hơn 0." });
        }

        if (!await db.Categories.AnyAsync(category => category.CategoryId == request.CategoryId, cancellationToken))
        {
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        }

        var product = new Product();
        Apply(request, product);
        db.Products.Add(product);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        }

        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, ToResponse(product));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null) return NotFound();
        if ((request.SellingPrice ?? request.Price) is not decimal price || price <= 0)
        {
            return BadRequest(new { message = "Giá bán phải lớn hơn 0." });
        }

        if (!await db.Categories.AnyAsync(category => category.CategoryId == request.CategoryId, cancellationToken))
        {
            return BadRequest(new { message = "Nhóm hàng không tồn tại." });
        }

        Apply(request, product);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Mã vạch đã tồn tại." });
        }

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var product = await db.Products.FindAsync([id], cancellationToken);
        if (product is null) return NotFound();
        db.Products.Remove(product);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Conflict(new { message = "Không thể xóa sản phẩm đã phát sinh đơn hàng." });
        }

        return NoContent();
    }

    private static void Apply(ProductRequest request, Product product)
    {
        product.Barcode = request.Barcode.Trim();
        product.ProductName = request.ProductName.Trim();
        product.SellingPrice = (request.SellingPrice ?? request.Price)!.Value;
        product.StockQuantity = request.StockQuantity;
        product.CategoryId = request.CategoryId;
    }

    private static ProductResponse ToResponse(Product product) => new(
        product.ProductId, product.Barcode, product.ProductName, product.SellingPrice, product.SellingPrice,
        product.StockQuantity, product.CategoryId);
}

public sealed class ProductRequest
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string Barcode { get; init; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 1)]
    public string ProductName { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "100000000")]
    public decimal? Price { get; init; }

    [Range(typeof(decimal), "0.01", "100000000")]
    public decimal? SellingPrice { get; init; }

    [Range(0, 1000000)]
    public int StockQuantity { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }
}

public sealed record ProductResponse(
    int ProductId,
    string Barcode,
    string ProductName,
    decimal Price,
    decimal SellingPrice,
    int StockQuantity,
    int CategoryId);
