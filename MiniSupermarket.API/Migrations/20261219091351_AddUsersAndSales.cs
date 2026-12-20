using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class AddUsersAndSales : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                    table.UniqueConstraint("AK_Users_Username", x => x.Username);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: true),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                    table.ForeignKey(
                        name: "FK_Orders_Users_CashierUsername",
                        column: x => x.CashierUsername,
                        principalTable: "Users",
                        principalColumn: "Username");
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId");
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 6, "Rau củ tươi", "Rau xanh, củ quả Đà Lạt" },
                    { 7, "Trái cây", "Trái cây tươi theo mùa" },
                    { 8, "Thịt tươi", "Thịt heo, bò, gà đóng khay" },
                    { 9, "Thủy hải sản", "Cá, tôm và hải sản tươi" },
                    { 10, "Trứng gia cầm", "Trứng gà, trứng vịt" },
                    { 11, "Gạo & Ngũ cốc", "Gạo ST25, đậu, ngũ cốc" },
                    { 12, "Thực phẩm đông lạnh", "Xúc xích, cá viên, chả giò" },
                    { 13, "Đồ hộp & Chế biến", "Cá hộp, thịt hộp, pate" },
                    { 14, "Chăm sóc cá nhân", "Dầu gội, sữa tắm, kem đánh răng" },
                    { 15, "Vệ sinh nhà cửa", "Nước rửa chén, bột giặt, giấy" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 4, "Khu phố 1, An Phước", "Nguyễn Ngọc Mai", "Chuẩn", "0900000101", 25 },
                    { 5, "Khu phố 2, An Phước", "Trần Minh Khang", "Bạc", "0900000102", 80 },
                    { 6, "Khu phố 3, An Phước", "Lê Thị Thanh Hà", "Vàng", "0900000103", 230 },
                    { 7, "Khu phố 1, An Phước", "Phạm Quốc Bảo", "Chuẩn", "0900000104", 32 },
                    { 8, "Khu phố 4, An Phước", "Võ Ngọc Lan", "Bạch Kim", "0900000105", 620 },
                    { 9, "Khu phố 2, An Phước", "Đặng Hoàng Nam", "Bạc", "0900000106", 115 },
                    { 10, "Khu phố 3, An Phước", "Bùi Thị Thu", "Chuẩn", "0900000107", 15 },
                    { 11, "Khu phố 4, An Phước", "Đỗ Minh Tâm", "Vàng", "0900000108", 280 },
                    { 12, "Khu phố 1, An Phước", "Hồ Anh Thư", "Bạc", "0900000109", 95 },
                    { 13, "Khu phố 2, An Phước", "Ngô Văn Huy", "Chuẩn", "0900000110", 45 },
                    { 14, "Khu phố 3, An Phước", "Dương Khánh Linh", "Vàng", "0900000111", 310 },
                    { 15, "Khu phố 4, An Phước", "Phan Đức Long", "Bạch Kim", "0900000112", 550 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 1, "8930000000019", 1, 24000m, "Bánh quy bơ 150g", 90 },
                    { 2, "8930000000026", 2, 12000m, "Nước cam ép 330ml", 120 },
                    { 3, "8930000000033", 3, 8500m, "Sữa tươi tiệt trùng 180ml", 180 },
                    { 4, "8930000000040", 4, 4500m, "Mì tôm chua cay 75g", 240 },
                    { 5, "8930000000057", 5, 49000m, "Dầu ăn thực vật 1 lít", 65 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Quản Trị", true, "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==", "Admin", "admin" },
                    { 2, "Trần Giám Đốc", true, "AQAAAAIAAYagAAAAEAwdoSIUGbjxL8K9T1tk/xMJoLAtYSFFjj3N7WxEnG9Wr+OVwY3ofE5cVmS6oisqNA==", "Admin", "admin02" },
                    { 3, "Lê Thu Ngân", true, "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==", "Cashier", "cashier" },
                    { 4, "Phạm Bán Hàng", true, "AQAAAAIAAYagAAAAEE7GKiPDNUTkj7H8dyh0/5/wiRiRRkRMyJpc4SR6jxgF+gT6yik+bJaDb2Jb8VuZTg==", "Cashier", "cashier02" },
                    { 5, "Hoàng Thu Ngân", true, "AQAAAAIAAYagAAAAEKKQPgNyAu3aQTuFJ4yuuDnqlyk8JjJMIqyxy9YVhfRDkIE0/tY9xbJYzzN6+eAE2g==", "Cashier", "cashier03" },
                    { 6, "Vũ Thị Quầy", true, "AQAAAAIAAYagAAAAEJOjnzH5R2MRVeWC3AWydA+xVbwp7xRUrEFNNX/w1q4XVonYKvi9uxPCyAy8ZXF6yg==", "Cashier", "cashier04" },
                    { 7, "Đỗ Bán Lẻ", true, "AQAAAAIAAYagAAAAEO4KhKxuoNqDEmJiuXlvtpnq2AurChVXUCiU8+vkQGRfrCa2PTzL8PckmTtvEYxp3Q==", "Cashier", "cashier05" },
                    { 8, "Hồ Ca Chiều", true, "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==", "Cashier", "cashier06" },
                    { 9, "Đỗ Anh Khoa", true, "AQAAAAIAAYagAAAAEEeQccFEhO0wdy3T2Yqw9KZCSpnrsTOHWZClNI+LmsiDLjecRN+rhYQkj/6JidBoNw==", "Cashier", "cashier07" },
                    { 10, "Ngô Quản Kho", true, "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==", "Warehouse", "warehouse01" },
                    { 11, "Bùi Kiểm Kê", true, "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==", "Warehouse", "ware02" },
                    { 12, "Dương Thủ Kho", true, "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==", "Warehouse", "ware03" },
                    { 13, "Lý Nhập Hàng", true, "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==", "Warehouse", "ware04" },
                    { 14, "Trương Vận Chuyển", false, "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==", "Warehouse", "ware05" },
                    { 15, "Mai Giám Sát", true, "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==", "Admin", "supervisor" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", new DateTime(2026, 12, 19, 8, 0, 0, 0, DateTimeKind.Unspecified), 1, 48000m, "AP-20261219-001", 4, 2 },
                    { 2, "cashier02", new DateTime(2026, 12, 19, 8, 30, 0, 0, DateTimeKind.Unspecified), 2, 36000m, "AP-20261219-002", 3, 3 },
                    { 3, "cashier03", new DateTime(2026, 12, 19, 9, 0, 0, 0, DateTimeKind.Unspecified), 3, 51000m, "AP-20261219-003", 5, 6 },
                    { 4, "cashier04", new DateTime(2026, 12, 19, 9, 30, 0, 0, DateTimeKind.Unspecified), 4, 22500m, "AP-20261219-004", 2, 5 },
                    { 5, "cashier05", new DateTime(2026, 12, 19, 10, 0, 0, 0, DateTimeKind.Unspecified), 5, 49000m, "AP-20261219-005", 4, 1 },
                    { 6, "cashier06", new DateTime(2026, 12, 19, 10, 30, 0, 0, DateTimeKind.Unspecified), 6, 28000m, "AP-20261219-006", 2, 2 },
                    { 7, "cashier07", new DateTime(2026, 12, 19, 11, 0, 0, 0, DateTimeKind.Unspecified), 7, 50000m, "AP-20261219-007", 5, 2 },
                    { 8, "cashier", new DateTime(2026, 12, 19, 11, 30, 0, 0, DateTimeKind.Unspecified), 8, 79000m, "AP-20261219-008", 7, 1 },
                    { 9, "cashier02", new DateTime(2026, 12, 19, 12, 0, 0, 0, DateTimeKind.Unspecified), 9, 95000m, "AP-20261219-009", 9, 1 },
                    { 10, "cashier03", new DateTime(2026, 12, 19, 12, 30, 0, 0, DateTimeKind.Unspecified), 10, 64000m, "AP-20261219-010", 6, 2 },
                    { 11, "cashier04", new DateTime(2026, 12, 19, 13, 0, 0, 0, DateTimeKind.Unspecified), 11, 105000m, "AP-20261219-011", 10, 1 },
                    { 12, "cashier05", new DateTime(2026, 12, 19, 13, 30, 0, 0, DateTimeKind.Unspecified), 12, 78000m, "AP-20261219-012", 7, 2 },
                    { 13, "cashier06", new DateTime(2026, 12, 19, 14, 0, 0, 0, DateTimeKind.Unspecified), 13, 57000m, "AP-20261219-013", 5, 3 },
                    { 14, "cashier07", new DateTime(2026, 12, 19, 14, 30, 0, 0, DateTimeKind.Unspecified), 14, 35000m, "AP-20261219-014", 3, 1 },
                    { 15, "cashier", new DateTime(2026, 12, 19, 15, 0, 0, 0, DateTimeKind.Unspecified), 15, 56000m, "AP-20261219-015", 5, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity" },
                values: new object[,]
                {
                    { 6, "8930000000064", 6, 14000m, "Cải ngọt 500g", 40 },
                    { 7, "8930000000071", 7, 25000m, "Chuối cau 1kg", 35 },
                    { 8, "8930000000088", 8, 79000m, "Thịt nạc heo 500g", 25 },
                    { 9, "8930000000095", 9, 95000m, "Tôm thẻ 500g", 20 },
                    { 10, "8930000000101", 10, 32000m, "Trứng gà 10 quả", 45 },
                    { 11, "8930000000118", 11, 105000m, "Gạo thơm 5kg", 55 },
                    { 12, "8930000000125", 12, 39000m, "Cá viên đông lạnh 500g", 60 },
                    { 13, "8930000000132", 13, 19000m, "Cá mòi sốt cà 155g", 90 },
                    { 14, "8930000000149", 14, 35000m, "Kem đánh răng bạc hà 180g", 45 },
                    { 15, "8930000000156", 15, 28000m, "Nước rửa chén chanh 750ml", 70 }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 48000m, 1, 1, 2, 24000m },
                    { 2, 36000m, 2, 2, 3, 12000m },
                    { 3, 51000m, 3, 3, 6, 8500m },
                    { 4, 22500m, 4, 4, 5, 4500m },
                    { 5, 49000m, 5, 5, 1, 49000m },
                    { 6, 28000m, 6, 6, 2, 14000m },
                    { 7, 50000m, 7, 7, 2, 25000m },
                    { 8, 79000m, 8, 8, 1, 79000m },
                    { 9, 95000m, 9, 9, 1, 95000m },
                    { 10, 64000m, 10, 10, 2, 32000m },
                    { 11, 105000m, 11, 11, 1, 105000m },
                    { 12, 78000m, 12, 12, 2, 39000m },
                    { 13, 57000m, 13, 13, 3, 19000m },
                    { 14, 35000m, 14, 14, 1, 35000m },
                    { 15, 56000m, 15, 15, 2, 28000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CashierUsername",
                table: "Orders",
                column: "CashierUsername");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 15);
        }
    }
}
