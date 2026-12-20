using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SyncBuoi4Accounts : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            foreach (var orderId in new[] { 1, 8, 15 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier02");
            }

            foreach (var orderId in new[] { 7, 14 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier06");
            }

            foreach (var userId in new[] { 1, 3, 8, 9, 10, 11, 12, 13 })
            {
                migrationBuilder.DeleteData("Users", "UserId", userId);
            }

            migrationBuilder.UpdateData("Users", "UserId", 14, "IsActive", true);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==", "Admin", "admin01" },
                    { 3, "Lê Thu Ngân", true, "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==", "Cashier", "cashier01" },
                    { 8, "Ngô Quản Kho", true, "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==", "Warehouse", "ware01" },
                    { 9, "Bùi Kiểm Kê", true, "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==", "Warehouse", "ware02" },
                    { 10, "Dương Thủ Kho", true, "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==", "Warehouse", "ware03" },
                    { 11, "Lý Nhập Hàng", true, "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==", "Warehouse", "ware04" },
                    { 12, "Đặng Hỗ Trợ", true, "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==", "Admin", "admin_backup" },
                    { 13, "Hồ Ca Chiều", true, "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==", "Cashier", "cashier06" }
                });

            foreach (var orderId in new[] { 1, 8, 15 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier01");
            }

            foreach (var orderId in new[] { 7, 14 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier06");
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            foreach (var orderId in new[] { 1, 8, 15 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier02");
            }

            foreach (var orderId in new[] { 7, 14 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier05");
            }

            foreach (var userId in new[] { 1, 3, 8, 9, 10, 11, 12, 13 })
            {
                migrationBuilder.DeleteData("Users", "UserId", userId);
            }

            migrationBuilder.UpdateData("Users", "UserId", 14, "IsActive", false);

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==", "Admin", "admin" },
                    { 3, "Lê Thu Ngân", true, "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==", "Cashier", "cashier" },
                    { 8, "Hồ Ca Chiều", true, "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==", "Cashier", "cashier06" },
                    { 9, "Đỗ Anh Khoa", true, "AQAAAAIAAYagAAAAEEeQccFEhO0wdy3T2Yqw9KZCSpnrsTOHWZClNI+LmsiDLjecRN+rhYQkj/6JidBoNw==", "Cashier", "cashier07" },
                    { 10, "Ngô Quản Kho", true, "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==", "Warehouse", "warehouse01" },
                    { 11, "Bùi Kiểm Kê", true, "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==", "Warehouse", "ware02" },
                    { 12, "Dương Thủ Kho", true, "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==", "Warehouse", "ware03" },
                    { 13, "Lý Nhập Hàng", true, "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==", "Warehouse", "ware04" }
                });

            foreach (var orderId in new[] { 1, 8, 15 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier");
            }

            foreach (var orderId in new[] { 7, 14 })
            {
                migrationBuilder.UpdateData("Orders", "OrderId", orderId, "CashierUsername", "cashier07");
            }
        }
    }
}
