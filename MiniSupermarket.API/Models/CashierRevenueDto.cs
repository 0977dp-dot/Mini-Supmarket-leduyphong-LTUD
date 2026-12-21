namespace MiniSupermarket.API.Models;

public sealed record CashierRevenueDto(
    string CashierUsername,
    int TotalOrders,
    decimal TotalRevenue,
    int TotalPointsAwarded);

public sealed record SellingProductDto(
    int ProductId,
    string ProductName,
    long TotalQuantity,
    decimal TotalRevenue);
