using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class Lab5StoredProcedures : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "int",
                nullable: true,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Số 12, đường Nguyễn Trãi, phường Bến Thành, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Số 45, đường Võ Văn Tần, phường Xuân Hòa, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Số 523, đường Phan Văn Trị, phường An Nhơn, TP. Hồ Chí Minh");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 101,
                column: "Address",
                value: "Số 18, Đường số 1, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 102,
                column: "Address",
                value: "Số 27, Đường số 2, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 103,
                column: "Address",
                value: "Số 36, Đường số 3, ấp An Lợi, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 104,
                column: "Address",
                value: "Số 52, Đường số 4, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 105,
                column: "Address",
                value: "Số 64, Đường số 5, ấp Tam An, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 106,
                column: "Address",
                value: "Số 75, Đường số 6, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 107,
                column: "Address",
                value: "Số 21, Đường số 7, ấp An Lợi, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 108,
                column: "Address",
                value: "Số 89, Đường số 8, ấp Tam An, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 109,
                column: "Address",
                value: "Số 33, Đường số 9, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 110,
                column: "Address",
                value: "Số 46, Đường số 10, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 111,
                column: "Address",
                value: "Số 107, Đường số 11, ấp An Lợi, xã An Phước, TP. Đồng Nai");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 112,
                column: "Address",
                value: "Số 120, Đường số 12, ấp Tam An, xã An Phước, TP. Đồng Nai");

            migrationBuilder.Sql("""
                EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByCashier
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT CashierUsername, COUNT(OrderId) AS TotalOrders,
                        SUM(FinalAmount) AS TotalRevenue, SUM(RewardPoints) AS TotalPointsAwarded
                    FROM dbo.Orders
                    GROUP BY CashierUsername
                    ORDER BY TotalRevenue DESC, CashierUsername;
                END');
                """);

            migrationBuilder.Sql("""
                EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_GetRevenueByDateRange
                    @FromDate datetime2, @ToDate datetime2
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT CashierUsername, COUNT(OrderId) AS TotalOrders,
                        SUM(FinalAmount) AS TotalRevenue, SUM(RewardPoints) AS TotalPointsAwarded
                    FROM dbo.Orders
                    WHERE CreatedDate >= @FromDate AND CreatedDate < @ToDate
                    GROUP BY CashierUsername
                    ORDER BY TotalRevenue DESC, CashierUsername;
                END');
                """);

            migrationBuilder.Sql("""
                EXEC(N'CREATE OR ALTER PROCEDURE dbo.sp_GetTop5SellingProducts
                    @FromDate datetime2 = NULL, @ToDate datetime2 = NULL
                AS
                BEGIN
                    SET NOCOUNT ON;
                    SELECT TOP (5) p.ProductId, p.ProductName,
                        SUM(CONVERT(bigint, d.Quantity)) AS TotalQuantity,
                        SUM(d.LineTotal) AS TotalRevenue
                    FROM dbo.OrderDetails d
                    INNER JOIN dbo.Products p ON p.ProductId = d.ProductId
                    INNER JOIN dbo.Orders o ON o.OrderId = d.OrderId
                    WHERE (@FromDate IS NULL OR o.CreatedDate >= @FromDate)
                        AND (@ToDate IS NULL OR o.CreatedDate < @ToDate)
                    GROUP BY p.ProductId, p.ProductName
                    ORDER BY TotalQuantity DESC, TotalRevenue DESC, p.ProductId;
                END');
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                IF EXISTS (SELECT 1 FROM dbo.Orders WHERE CustomerId IS NULL)
                    THROW 50001, 'Cannot revert while guest orders exist.', 1;
                DROP PROCEDURE IF EXISTS dbo.sp_GetTop5SellingProducts;
                DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByDateRange;
                DROP PROCEDURE IF EXISTS dbo.sp_GetRevenueByCashier;
                """);
            migrationBuilder.AlterColumn<int>(
                name: "CustomerId",
                table: "Orders",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldNullable: true);

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 1,
                column: "Address",
                value: "Quận 1, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 2,
                column: "Address",
                value: "Quận 3, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 3,
                column: "Address",
                value: "Quận Gò Vấp, TP. HCM");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 101,
                column: "Address",
                value: "Khu phố 1, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 102,
                column: "Address",
                value: "Khu phố 2, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 103,
                column: "Address",
                value: "Khu phố 3, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 104,
                column: "Address",
                value: "Khu phố 1, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 105,
                column: "Address",
                value: "Khu phố 4, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 106,
                column: "Address",
                value: "Khu phố 2, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 107,
                column: "Address",
                value: "Khu phố 3, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 108,
                column: "Address",
                value: "Khu phố 4, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 109,
                column: "Address",
                value: "Khu phố 1, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 110,
                column: "Address",
                value: "Khu phố 2, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 111,
                column: "Address",
                value: "Khu phố 3, An Phước");

            migrationBuilder.UpdateData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 112,
                column: "Address",
                value: "Khu phố 4, An Phước");
        }
    }
}
