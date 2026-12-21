using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Models;

public sealed class CartItemCheckoutDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; init; }

    [Range(1, 1000)]
    public int Quantity { get; init; }

    // Chỉ phục vụ tương thích với POS cũ; máy chủ tự đọc giá bán từ SQL Server.
    public decimal? UnitPrice { get; init; }
}

public sealed class CheckoutRequestDto
{
    [StringLength(50)]
    public string? CashierUsername { get; init; }

    [Range(1, int.MaxValue)]
    public int? CustomerId { get; init; }

    [StringLength(15)]
    public string? CustomerPhone { get; init; }

    [Required, MinLength(1), MaxLength(100)]
    public List<CartItemCheckoutDto> Items { get; init; } = [];
}
