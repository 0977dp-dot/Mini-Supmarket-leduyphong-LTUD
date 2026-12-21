using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data.Seeders;

internal static class DatabaseSeeder
{
    public static void Seed(ModelBuilder modelBuilder)
    {
        SeedUsers(modelBuilder);
        SeedCategories(modelBuilder);
        SeedCustomers(modelBuilder);

        var products = CreateProducts();
        modelBuilder.Entity<Product>().HasData(products);
        SeedSales(modelBuilder, products);
    }

    private static void SeedUsers(ModelBuilder modelBuilder)
    {
        // Hash ASP.NET Core Identity của mật khẩu mẫu, dùng salt riêng cho từng người dùng.
        // Các hash cố định để migration luôn có cùng dữ liệu mẫu.
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin", FullName = "Lê Quang Minh", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==" },
            new User { UserId = 2, Username = "admin02", FullName = "Nguyễn Thị Minh Anh", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEAwdoSIUGbjxL8K9T1tk/xMJoLAtYSFFjj3N7WxEnG9Wr+OVwY3ofE5cVmS6oisqNA==" },
            new User { UserId = 3, Username = "cashier", FullName = "Trần Hoài An", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==" },
            new User { UserId = 4, Username = "cashier02", FullName = "Phạm Gia Hân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEE7GKiPDNUTkj7H8dyh0/5/wiRiRRkRMyJpc4SR6jxgF+gT6yik+bJaDb2Jb8VuZTg==" },
            new User { UserId = 5, Username = "cashier03", FullName = "Võ Thùy Trang", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEKKQPgNyAu3aQTuFJ4yuuDnqlyk8JjJMIqyxy9YVhfRDkIE0/tY9xbJYzzN6+eAE2g==" },
            new User { UserId = 6, Username = "cashier04", FullName = "Lê Minh Phương", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEJOjnzH5R2MRVeWC3AWydA+xVbwp7xRUrEFNNX/w1q4XVonYKvi9uxPCyAy8ZXF6yg==" },
            new User { UserId = 7, Username = "cashier05", FullName = "Đặng Tú Uyên", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEO4KhKxuoNqDEmJiuXlvtpnq2AurChVXUCiU8+vkQGRfrCa2PTzL8PckmTtvEYxp3Q==" },
            new User { UserId = 8, Username = "cashier06", FullName = "Bùi Ngọc Bích", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==" },
            new User { UserId = 9, Username = "cashier07", FullName = "Đỗ Anh Khoa", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEEeQccFEhO0wdy3T2Yqw9KZCSpnrsTOHWZClNI+LmsiDLjecRN+rhYQkj/6JidBoNw==" },
            new User { UserId = 10, Username = "cashier08", FullName = "Hồ Thanh Vy", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFPOzXU2xekQJpteF6UpcepnDvqLBJ1BGZTqZG1lYbPM29hmu7fH7wx7FknTLtKNFw==" },
            new User { UserId = 11, Username = "warehouse01", FullName = "Ngô Thành Đạt", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==" },
            new User { UserId = 12, Username = "warehouse02", FullName = "Phan Quang Vinh", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==" },
            new User { UserId = 13, Username = "warehouse03", FullName = "Dương Đức Thành", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==" },
            new User { UserId = 14, Username = "warehouse04", FullName = "Lý Văn Phúc", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==" },
            new User { UserId = 15, Username = "warehouse05", FullName = "Mai Hữu Khánh", Role = "Warehouse", IsActive = false, PasswordHash = "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==" });
    }

    private static void SeedCategories(ModelBuilder modelBuilder)
    {
        // Giữ nguyên năm dòng mẫu của Lab 3; ID 101-110 dành cho dữ liệu bổ sung.
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
            new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
            new Category { CategoryId = 101, CategoryName = "Rau củ tươi", Description = "Rau xanh, củ quả dùng trong bữa ăn hằng ngày" },
            new Category { CategoryId = 102, CategoryName = "Trái cây", Description = "Trái cây tươi theo mùa" },
            new Category { CategoryId = 103, CategoryName = "Thịt tươi", Description = "Thịt heo, bò, gà đóng khay" },
            new Category { CategoryId = 104, CategoryName = "Thủy hải sản", Description = "Cá, tôm và hải sản tươi" },
            new Category { CategoryId = 105, CategoryName = "Trứng gia cầm", Description = "Trứng gà, trứng vịt" },
            new Category { CategoryId = 106, CategoryName = "Gạo & Ngũ cốc", Description = "Gạo, bột và các loại hạt" },
            new Category { CategoryId = 107, CategoryName = "Thực phẩm đông lạnh", Description = "Thực phẩm bảo quản đông lạnh" },
            new Category { CategoryId = 108, CategoryName = "Đồ hộp & Thực phẩm chế biến", Description = "Cá hộp, thịt hộp và thực phẩm chế biến" },
            new Category { CategoryId = 109, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, xà phòng, kem đánh răng" },
            new Category { CategoryId = 110, CategoryName = "Vệ sinh nhà cửa", Description = "Nước rửa chén, bột giặt, giấy vệ sinh" });
    }

    private static void SeedCustomers(ModelBuilder modelBuilder)
    {
        // Giữ nguyên ba dòng mẫu trước đây và bổ sung 12 khách hàng minh họa.
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Số 12, đường Nguyễn Trãi, phường Bến Thành, TP. Hồ Chí Minh", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Số 45, đường Võ Văn Tần, phường Xuân Hòa, TP. Hồ Chí Minh", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Số 523, đường Phan Văn Trị, phường An Nhơn, TP. Hồ Chí Minh", MembershipRank = "Chuẩn", RewardPoints = 10 },
            new Customer { CustomerId = 101, CustomerName = "Nguyễn Ngọc Mai", PhoneNumber = "0900000101", Address = "Số 18, Đường số 1, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Chuẩn", RewardPoints = 25 },
            new Customer { CustomerId = 102, CustomerName = "Trần Minh Khang", PhoneNumber = "0900000102", Address = "Số 27, Đường số 2, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Bạc", RewardPoints = 80 },
            new Customer { CustomerId = 103, CustomerName = "Lê Thị Thanh Hà", PhoneNumber = "0900000103", Address = "Số 36, Đường số 3, ấp An Lợi, xã An Phước, TP. Đồng Nai", MembershipRank = "Vàng", RewardPoints = 230 },
            new Customer { CustomerId = 104, CustomerName = "Phạm Quốc Bảo", PhoneNumber = "0900000104", Address = "Số 52, Đường số 4, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Chuẩn", RewardPoints = 32 },
            new Customer { CustomerId = 105, CustomerName = "Võ Ngọc Lan", PhoneNumber = "0900000105", Address = "Số 64, Đường số 5, ấp Tam An, xã An Phước, TP. Đồng Nai", MembershipRank = "Bạch Kim", RewardPoints = 620 },
            new Customer { CustomerId = 106, CustomerName = "Đặng Hoàng Nam", PhoneNumber = "0900000106", Address = "Số 75, Đường số 6, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Bạc", RewardPoints = 115 },
            new Customer { CustomerId = 107, CustomerName = "Bùi Thị Thu", PhoneNumber = "0900000107", Address = "Số 21, Đường số 7, ấp An Lợi, xã An Phước, TP. Đồng Nai", MembershipRank = "Chuẩn", RewardPoints = 15 },
            new Customer { CustomerId = 108, CustomerName = "Đỗ Minh Tâm", PhoneNumber = "0900000108", Address = "Số 89, Đường số 8, ấp Tam An, xã An Phước, TP. Đồng Nai", MembershipRank = "Vàng", RewardPoints = 280 },
            new Customer { CustomerId = 109, CustomerName = "Hồ Anh Thư", PhoneNumber = "0900000109", Address = "Số 33, Đường số 9, ấp Phước Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Bạc", RewardPoints = 95 },
            new Customer { CustomerId = 110, CustomerName = "Ngô Văn Huy", PhoneNumber = "0900000110", Address = "Số 46, Đường số 10, ấp Thanh Nguyên, xã An Phước, TP. Đồng Nai", MembershipRank = "Chuẩn", RewardPoints = 45 },
            new Customer { CustomerId = 111, CustomerName = "Dương Khánh Linh", PhoneNumber = "0900000111", Address = "Số 107, Đường số 11, ấp An Lợi, xã An Phước, TP. Đồng Nai", MembershipRank = "Vàng", RewardPoints = 310 },
            new Customer { CustomerId = 112, CustomerName = "Phan Đức Long", PhoneNumber = "0900000112", Address = "Số 120, Đường số 12, ấp Tam An, xã An Phước, TP. Đồng Nai", MembershipRank = "Bạch Kim", RewardPoints = 550 });
    }

    private static Product[] CreateProducts()
    {
        return
        [
            new Product { ProductId = 101, Barcode = "8930000000019", ProductName = "Bánh quy bơ 150g", CategoryId = 1, CostPrice = 18000m, SellingPrice = 24000m, StockQuantity = 90, Unit = "Gói" },
            new Product { ProductId = 102, Barcode = "8930000000026", ProductName = "Nước cam ép 330ml", CategoryId = 2, CostPrice = 8500m, SellingPrice = 12000m, StockQuantity = 120, Unit = "Chai" },
            new Product { ProductId = 103, Barcode = "8930000000033", ProductName = "Sữa tươi tiệt trùng 180ml", CategoryId = 3, CostPrice = 6500m, SellingPrice = 8500m, StockQuantity = 180, Unit = "Hộp" },
            new Product { ProductId = 104, Barcode = "8930000000040", ProductName = "Mì tôm chua cay 75g", CategoryId = 4, CostPrice = 3000m, SellingPrice = 4500m, StockQuantity = 240, Unit = "Gói" },
            new Product { ProductId = 105, Barcode = "8930000000057", ProductName = "Dầu ăn thực vật 1 lít", CategoryId = 5, CostPrice = 39000m, SellingPrice = 49000m, StockQuantity = 65, Unit = "Chai" },
            new Product { ProductId = 106, Barcode = "8930000000064", ProductName = "Cải ngọt 500g", CategoryId = 101, CostPrice = 9000m, SellingPrice = 14000m, StockQuantity = 40, Unit = "Bó" },
            new Product { ProductId = 107, Barcode = "8930000000071", ProductName = "Chuối cau 1kg", CategoryId = 102, CostPrice = 18000m, SellingPrice = 25000m, StockQuantity = 35, Unit = "Kg" },
            new Product { ProductId = 108, Barcode = "8930000000088", ProductName = "Thịt nạc heo 500g", CategoryId = 103, CostPrice = 65000m, SellingPrice = 79000m, StockQuantity = 25, Unit = "Khay" },
            new Product { ProductId = 109, Barcode = "8930000000095", ProductName = "Tôm thẻ 500g", CategoryId = 104, CostPrice = 75000m, SellingPrice = 95000m, StockQuantity = 20, Unit = "Khay" },
            new Product { ProductId = 110, Barcode = "8930000000101", ProductName = "Trứng gà 10 quả", CategoryId = 105, CostPrice = 24500m, SellingPrice = 32000m, StockQuantity = 45, Unit = "Vỉ" },
            new Product { ProductId = 111, Barcode = "8930000000118", ProductName = "Gạo thơm 5kg", CategoryId = 106, CostPrice = 88000m, SellingPrice = 105000m, StockQuantity = 55, Unit = "Túi" },
            new Product { ProductId = 112, Barcode = "8930000000125", ProductName = "Cá viên đông lạnh 500g", CategoryId = 107, CostPrice = 29000m, SellingPrice = 39000m, StockQuantity = 60, Unit = "Gói" },
            new Product { ProductId = 113, Barcode = "8930000000132", ProductName = "Cá mòi sốt cà 155g", CategoryId = 108, CostPrice = 14000m, SellingPrice = 19000m, StockQuantity = 90, Unit = "Hộp" },
            new Product { ProductId = 114, Barcode = "8930000000149", ProductName = "Kem đánh răng bạc hà 180g", CategoryId = 109, CostPrice = 27000m, SellingPrice = 35000m, StockQuantity = 45, Unit = "Tuýp" },
            new Product { ProductId = 115, Barcode = "8930000000156", ProductName = "Nước rửa chén chanh 750ml", CategoryId = 110, CostPrice = 20000m, SellingPrice = 28000m, StockQuantity = 70, Unit = "Chai" }
        ];
    }

    private static void SeedSales(ModelBuilder modelBuilder, Product[] products)
    {
        // Mỗi hóa đơn có một chi tiết để cả hai bảng đều có đúng 15 dòng mẫu.
        var sales = new (int CustomerId, int ProductId, int Quantity, string Cashier)[]
        {
            (1, 101, 2, "cashier"),
            (2, 102, 3, "cashier02"),
            (3, 103, 6, "cashier03"),
            (101, 104, 5, "cashier04"),
            (102, 105, 1, "cashier05"),
            (103, 106, 2, "cashier06"),
            (104, 107, 2, "cashier07"),
            (105, 108, 1, "cashier08"),
            (106, 109, 1, "cashier"),
            (107, 110, 2, "cashier02"),
            (108, 111, 1, "cashier03"),
            (109, 112, 2, "cashier04"),
            (110, 113, 3, "cashier05"),
            (111, 114, 1, "cashier06"),
            (112, 115, 2, "cashier07")
        };

        var orders = new List<Order>();
        var details = new List<OrderDetail>();

        for (int i = 0; i < sales.Length; i++)
        {
            var sale = sales[i];
            var product = products.Single(product => product.ProductId == sale.ProductId);
            int orderId = i + 1;
            decimal amount = product.SellingPrice * sale.Quantity;

            orders.Add(new Order
            {
                OrderId = orderId,
                OrderCode = $"AP-20260607-{orderId:000}",
                CreatedDate = new DateTime(2026, 6, 7, 7, 30, 0).AddMinutes(30 * i),
                CashierUsername = sale.Cashier,
                CustomerId = sale.CustomerId,
                TotalItems = sale.Quantity,
                FinalAmount = amount,
                RewardPoints = (int)(amount / 10000m)
            });

            details.Add(new OrderDetail
            {
                OrderDetailId = orderId,
                OrderId = orderId,
                ProductId = sale.ProductId,
                Quantity = sale.Quantity,
                UnitPrice = product.SellingPrice,
                LineTotal = amount
            });
        }

        modelBuilder.Entity<Order>().HasData(orders);
        modelBuilder.Entity<OrderDetail>().HasData(details);
    }
}
