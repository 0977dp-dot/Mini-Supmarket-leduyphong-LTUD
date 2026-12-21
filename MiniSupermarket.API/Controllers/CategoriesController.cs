using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class CategoriesController(SupermarketDbContext context) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        var categories = await context.Categories.AsNoTracking()
            .OrderBy(category => category.CategoryId)
            .ToListAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id, CancellationToken cancellationToken)
    {
        var category = await context.Categories.AsNoTracking()
            .SingleOrDefaultAsync(category => category.CategoryId == id, cancellationToken);
        return category is null
            ? NotFound(new { message = "Không tìm thấy nhóm hàng!" })
            : Ok(category);
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(keyword))
        {
            return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
        }

        var categories = await context.Categories.AsNoTracking()
            .Where(category => category.CategoryName.Contains(keyword))
            .OrderBy(category => category.CategoryId)
            .ToListAsync(cancellationToken);
        return Ok(categories);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Create(Category request, CancellationToken cancellationToken)
    {
        var category = new Category
        {
            CategoryName = request.CategoryName,
            Description = request.Description
        };
        context.Categories.Add(category);
        return await SaveCategoryAsync(category, isNew: true, cancellationToken);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Update(int id, Category request, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
        }

        category.CategoryName = request.CategoryName;
        category.Description = request.Description;
        return await SaveCategoryAsync(category, isNew: false, cancellationToken);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var category = await context.Categories.FindAsync([id], cancellationToken);
        if (category is null)
        {
            return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
        }

        context.Categories.Remove(category);
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        {
            return Conflict(new { message = "Không thể xóa nhóm hàng đang có sản phẩm." });
        }

        return NoContent();
    }

    [HttpGet("admin-dashboard")]
    [Authorize(Roles = "Admin")]
    public IActionResult GetAdminDashboard()
    {
        return Ok(new { message = "Chào mừng Admin!" });
    }

    [HttpGet("staff-pos")]
    [Authorize(Roles = "Admin,Cashier")]
    public IActionResult GetStaffPos()
    {
        return Ok(new { message = "Màn hình POS thu ngân đã sẵn sàng." });
    }

    private async Task<IActionResult> SaveCategoryAsync(Category category, bool isNew, CancellationToken cancellationToken)
    {
        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        {
            return Conflict(new { message = "Tên nhóm hàng đã tồn tại trong hệ thống!" });
        }

        return isNew
            ? CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category)
            : NoContent();
    }
}
