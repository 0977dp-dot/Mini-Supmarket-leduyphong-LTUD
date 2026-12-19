using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class SyncFullSchemaAndSeeders : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Price",
                table: "Products",
                newName: "SellingPrice");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

            migrationBuilder.AddColumn<decimal>(
                name: "CostPrice",
                table: "Products",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<string>(
                name: "Unit",
                table: "Products",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "Cái");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false),
                    CreatedDate = table.Column<DateTime>(type: "datetime", nullable: false, defaultValueSql: "GETDATE()"),
                    CashierUsername = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TotalItems = table.Column<int>(type: "int", nullable: false),
                    FinalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId");
                });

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
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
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
                    table.CheckConstraint("CK_OrderDetails_LineTotal", "[LineTotal] = [Quantity] * [UnitPrice]");
                    table.CheckConstraint("CK_OrderDetails_Quantity", "[Quantity] > 0");
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId");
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
                    { 101, "Rau củ tươi", "Rau xanh, củ quả dùng trong bữa ăn hằng ngày" },
                    { 102, "Trái cây", "Trái cây tươi theo mùa" },
                    { 103, "Thịt tươi", "Thịt heo, bò, gà đóng khay" },
                    { 104, "Thủy hải sản", "Cá, tôm và hải sản tươi" },
                    { 105, "Trứng gia cầm", "Trứng gà, trứng vịt" },
                    { 106, "Gạo & Ngũ cốc", "Gạo, bột và các loại hạt" },
                    { 107, "Thực phẩm đông lạnh", "Thực phẩm bảo quản đông lạnh" },
                    { 108, "Đồ hộp & Thực phẩm chế biến", "Cá hộp, thịt hộp và thực phẩm chế biến" },
                    { 109, "Chăm sóc cá nhân", "Dầu gội, xà phòng, kem đánh răng" },
                    { 110, "Vệ sinh nhà cửa", "Nước rửa chén, bột giặt, giấy vệ sinh" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 101, "Khu phố 1, An Phước", "Nguyễn Ngọc Mai", "Chuẩn", "0900000101", 25 },
                    { 102, "Khu phố 2, An Phước", "Trần Minh Khang", "Bạc", "0900000102", 80 },
                    { 103, "Khu phố 3, An Phước", "Lê Thị Thanh Hà", "Vàng", "0900000103", 230 },
                    { 104, "Khu phố 1, An Phước", "Phạm Quốc Bảo", "Chuẩn", "0900000104", 32 },
                    { 105, "Khu phố 4, An Phước", "Võ Ngọc Lan", "Bạch Kim", "0900000105", 620 },
                    { 106, "Khu phố 2, An Phước", "Đặng Hoàng Nam", "Bạc", "0900000106", 115 },
                    { 107, "Khu phố 3, An Phước", "Bùi Thị Thu", "Chuẩn", "0900000107", 15 },
                    { 108, "Khu phố 4, An Phước", "Đỗ Minh Tâm", "Vàng", "0900000108", 280 },
                    { 109, "Khu phố 1, An Phước", "Hồ Anh Thư", "Bạc", "0900000109", 95 },
                    { 110, "Khu phố 2, An Phước", "Ngô Văn Huy", "Chuẩn", "0900000110", 45 },
                    { 111, "Khu phố 3, An Phước", "Dương Khánh Linh", "Vàng", "0900000111", 310 },
                    { 112, "Khu phố 4, An Phước", "Phan Đức Long", "Bạch Kim", "0900000112", 550 }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 1, "cashier", new DateTime(2026, 6, 7, 7, 30, 0, 0, DateTimeKind.Unspecified), 1, 48000m, "AP-20260607-001", 4, 2 },
                    { 2, "cashier02", new DateTime(2026, 6, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), 2, 36000m, "AP-20260607-002", 3, 3 },
                    { 3, "cashier03", new DateTime(2026, 6, 7, 8, 30, 0, 0, DateTimeKind.Unspecified), 3, 51000m, "AP-20260607-003", 5, 6 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 101, "8930000000019", 1, 18000m, "Bánh quy bơ 150g", 24000m, 90, "Gói" },
                    { 102, "8930000000026", 2, 8500m, "Nước cam ép 330ml", 12000m, 120, "Chai" },
                    { 103, "8930000000033", 3, 6500m, "Sữa tươi tiệt trùng 180ml", 8500m, 180, "Hộp" },
                    { 104, "8930000000040", 4, 3000m, "Mì tôm chua cay 75g", 4500m, 240, "Gói" },
                    { 105, "8930000000057", 5, 39000m, "Dầu ăn thực vật 1 lít", 49000m, 65, "Chai" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Lê Quang Minh", true, "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==", "Admin", "admin" },
                    { 2, "Nguyễn Thị Minh Anh", true, "AQAAAAIAAYagAAAAEAwdoSIUGbjxL8K9T1tk/xMJoLAtYSFFjj3N7WxEnG9Wr+OVwY3ofE5cVmS6oisqNA==", "Admin", "admin02" },
                    { 3, "Trần Hoài An", true, "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==", "Cashier", "cashier" },
                    { 4, "Phạm Gia Hân", true, "AQAAAAIAAYagAAAAEE7GKiPDNUTkj7H8dyh0/5/wiRiRRkRMyJpc4SR6jxgF+gT6yik+bJaDb2Jb8VuZTg==", "Cashier", "cashier02" },
                    { 5, "Võ Thùy Trang", true, "AQAAAAIAAYagAAAAEKKQPgNyAu3aQTuFJ4yuuDnqlyk8JjJMIqyxy9YVhfRDkIE0/tY9xbJYzzN6+eAE2g==", "Cashier", "cashier03" },
                    { 6, "Lê Minh Phương", true, "AQAAAAIAAYagAAAAEJOjnzH5R2MRVeWC3AWydA+xVbwp7xRUrEFNNX/w1q4XVonYKvi9uxPCyAy8ZXF6yg==", "Cashier", "cashier04" },
                    { 7, "Đặng Tú Uyên", true, "AQAAAAIAAYagAAAAEO4KhKxuoNqDEmJiuXlvtpnq2AurChVXUCiU8+vkQGRfrCa2PTzL8PckmTtvEYxp3Q==", "Cashier", "cashier05" },
                    { 8, "Bùi Ngọc Bích", true, "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==", "Cashier", "cashier06" },
                    { 9, "Đỗ Anh Khoa", true, "AQAAAAIAAYagAAAAEEeQccFEhO0wdy3T2Yqw9KZCSpnrsTOHWZClNI+LmsiDLjecRN+rhYQkj/6JidBoNw==", "Cashier", "cashier07" },
                    { 10, "Hồ Thanh Vy", true, "AQAAAAIAAYagAAAAEFPOzXU2xekQJpteF6UpcepnDvqLBJ1BGZTqZG1lYbPM29hmu7fH7wx7FknTLtKNFw==", "Cashier", "cashier08" },
                    { 11, "Ngô Thành Đạt", true, "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==", "Warehouse", "warehouse01" },
                    { 12, "Phan Quang Vinh", true, "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==", "Warehouse", "warehouse02" },
                    { 13, "Dương Đức Thành", true, "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==", "Warehouse", "warehouse03" },
                    { 14, "Lý Văn Phúc", true, "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==", "Warehouse", "warehouse04" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "PasswordHash", "Role", "Username" },
                values: new object[] { 15, "Mai Hữu Khánh", "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==", "Warehouse", "warehouse05" });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 48000m, 1, 101, 2, 24000m },
                    { 2, 36000m, 2, 102, 3, 12000m },
                    { 3, 51000m, 3, 103, 6, 8500m }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CashierUsername", "CreatedDate", "CustomerId", "FinalAmount", "OrderCode", "RewardPoints", "TotalItems" },
                values: new object[,]
                {
                    { 4, "cashier04", new DateTime(2026, 6, 7, 9, 0, 0, 0, DateTimeKind.Unspecified), 101, 22500m, "AP-20260607-004", 2, 5 },
                    { 5, "cashier05", new DateTime(2026, 6, 7, 9, 30, 0, 0, DateTimeKind.Unspecified), 102, 49000m, "AP-20260607-005", 4, 1 },
                    { 6, "cashier06", new DateTime(2026, 6, 7, 10, 0, 0, 0, DateTimeKind.Unspecified), 103, 28000m, "AP-20260607-006", 2, 2 },
                    { 7, "cashier07", new DateTime(2026, 6, 7, 10, 30, 0, 0, DateTimeKind.Unspecified), 104, 50000m, "AP-20260607-007", 5, 2 },
                    { 8, "cashier08", new DateTime(2026, 6, 7, 11, 0, 0, 0, DateTimeKind.Unspecified), 105, 79000m, "AP-20260607-008", 7, 1 },
                    { 9, "cashier", new DateTime(2026, 6, 7, 11, 30, 0, 0, DateTimeKind.Unspecified), 106, 95000m, "AP-20260607-009", 9, 1 },
                    { 10, "cashier02", new DateTime(2026, 6, 7, 12, 0, 0, 0, DateTimeKind.Unspecified), 107, 64000m, "AP-20260607-010", 6, 2 },
                    { 11, "cashier03", new DateTime(2026, 6, 7, 12, 30, 0, 0, DateTimeKind.Unspecified), 108, 105000m, "AP-20260607-011", 10, 1 },
                    { 12, "cashier04", new DateTime(2026, 6, 7, 13, 0, 0, 0, DateTimeKind.Unspecified), 109, 78000m, "AP-20260607-012", 7, 2 },
                    { 13, "cashier05", new DateTime(2026, 6, 7, 13, 30, 0, 0, DateTimeKind.Unspecified), 110, 57000m, "AP-20260607-013", 5, 3 },
                    { 14, "cashier06", new DateTime(2026, 6, 7, 14, 0, 0, 0, DateTimeKind.Unspecified), 111, 35000m, "AP-20260607-014", 3, 1 },
                    { 15, "cashier07", new DateTime(2026, 6, 7, 14, 30, 0, 0, DateTimeKind.Unspecified), 112, 56000m, "AP-20260607-015", 5, 2 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "CostPrice", "ProductName", "SellingPrice", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 106, "8930000000064", 101, 9000m, "Cải ngọt 500g", 14000m, 40, "Bó" },
                    { 107, "8930000000071", 102, 18000m, "Chuối cau 1kg", 25000m, 35, "Kg" },
                    { 108, "8930000000088", 103, 65000m, "Thịt nạc heo 500g", 79000m, 25, "Khay" },
                    { 109, "8930000000095", 104, 75000m, "Tôm thẻ 500g", 95000m, 20, "Khay" },
                    { 110, "8930000000101", 105, 24500m, "Trứng gà 10 quả", 32000m, 45, "Vỉ" },
                    { 111, "8930000000118", 106, 88000m, "Gạo thơm 5kg", 105000m, 55, "Túi" },
                    { 112, "8930000000125", 107, 29000m, "Cá viên đông lạnh 500g", 39000m, 60, "Gói" },
                    { 113, "8930000000132", 108, 14000m, "Cá mòi sốt cà 155g", 19000m, 90, "Hộp" },
                    { 114, "8930000000149", 109, 27000m, "Kem đánh răng bạc hà 180g", 35000m, 45, "Tuýp" },
                    { 115, "8930000000156", 110, 20000m, "Nước rửa chén chanh 750ml", 28000m, 70, "Chai" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "LineTotal", "OrderId", "ProductId", "Quantity", "UnitPrice" },
                values: new object[,]
                {
                    { 4, 22500m, 4, 104, 5, 4500m },
                    { 5, 49000m, 5, 105, 1, 49000m },
                    { 6, 28000m, 6, 106, 2, 14000m },
                    { 7, 50000m, 7, 107, 2, 25000m },
                    { 8, 79000m, 8, 108, 1, 79000m },
                    { 9, 95000m, 9, 109, 1, 95000m },
                    { 10, 64000m, 10, 110, 2, 32000m },
                    { 11, 105000m, 11, 111, 1, 105000m },
                    { 12, 78000m, 12, 112, 2, 39000m },
                    { 13, 57000m, 13, 113, 3, 19000m },
                    { 14, 35000m, 14, 114, 1, 35000m },
                    { 15, 56000m, 15, 115, 2, 28000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_CostPrice",
                table: "Products",
                sql: "[CostPrice] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_SellingPrice",
                table: "Products",
                sql: "[SellingPrice] >= 0");

            migrationBuilder.AddCheckConstraint(
                name: "CK_Products_StockQuantity",
                table: "Products",
                sql: "[StockQuantity] >= 0");

            migrationBuilder.CreateIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories",
                column: "CategoryName",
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
                name: "Users");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropIndex(
                name: "IX_Products_Barcode",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_CostPrice",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_SellingPrice",
                table: "Products");

            migrationBuilder.DropCheckConstraint(
                name: "CK_Products_StockQuantity",
                table: "Products");

            migrationBuilder.DropIndex(
                name: "IX_Categories_CategoryName",
                table: "Categories");

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Customers",
                keyColumn: "CustomerId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 110);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 111);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 112);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 113);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 114);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 115);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 101);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 102);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 103);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 104);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 105);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 106);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 107);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 108);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 109);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 110);

            migrationBuilder.DropColumn(
                name: "CostPrice",
                table: "Products");

            migrationBuilder.DropColumn(
                name: "Unit",
                table: "Products");

            migrationBuilder.RenameColumn(
                name: "SellingPrice",
                table: "Products",
                newName: "Price");

            migrationBuilder.AlterColumn<string>(
                name: "Barcode",
                table: "Products",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "varchar(50)",
                oldMaxLength: 50);
        }
    }
}
