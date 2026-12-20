using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public class SupermarketDbContext(DbContextOptions<SupermarketDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderDetail> OrderDetails => Set<OrderDetail>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Product>()
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<Product>().HasIndex(product => product.Barcode).IsUnique();
        modelBuilder.Entity<User>().HasIndex(user => user.Username).IsUnique();
        modelBuilder.Entity<Order>().HasIndex(order => order.OrderCode).IsUnique();
        modelBuilder.Entity<Order>()
            .HasOne(order => order.Customer)
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<Order>()
            .HasOne<User>()
            .WithMany()
            .HasForeignKey(order => order.CashierUsername)
            .HasPrincipalKey(user => user.Username)
            .OnDelete(DeleteBehavior.NoAction);
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Order)
            .WithMany(order => order.OrderDetails)
            .HasForeignKey(detail => detail.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<OrderDetail>()
            .HasOne(detail => detail.Product)
            .WithMany()
            .HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        // 1. Seed 15 Categories
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Bánh kẹo & Đồ ăn vặt", Description = "Snack, bánh quy, kẹo dẻo" },
            new Category { CategoryId = 2, CategoryName = "Nước giải khát & Trà", Description = "Nước ngọt, nước khoáng, trà" },
            new Category { CategoryId = 3, CategoryName = "Sữa & Sản phẩm từ sữa", Description = "Sữa tươi, sữa chua, phô mai" },
            new Category { CategoryId = 4, CategoryName = "Mì gói & Thực phẩm ăn liền", Description = "Mì ăn liền, phở khô, cháo gói" },
            new Category { CategoryId = 5, CategoryName = "Gia vị & Dầu ăn", Description = "Nước mắm, hạt nêm, dầu thực vật" },
            new Category { CategoryId = 6, CategoryName = "Rau củ tươi", Description = "Rau xanh, củ quả Đà Lạt" },
            new Category { CategoryId = 7, CategoryName = "Trái cây", Description = "Trái cây tươi theo mùa" },
            new Category { CategoryId = 8, CategoryName = "Thịt tươi", Description = "Thịt heo, bò, gà đóng khay" },
            new Category { CategoryId = 9, CategoryName = "Thủy hải sản", Description = "Cá, tôm và hải sản tươi" },
            new Category { CategoryId = 10, CategoryName = "Trứng gia cầm", Description = "Trứng gà, trứng vịt" },
            new Category { CategoryId = 11, CategoryName = "Gạo & Ngũ cốc", Description = "Gạo ST25, đậu, ngũ cốc" },
            new Category { CategoryId = 12, CategoryName = "Thực phẩm đông lạnh", Description = "Xúc xích, cá viên, chả giò" },
            new Category { CategoryId = 13, CategoryName = "Đồ hộp & Chế biến", Description = "Cá hộp, thịt hộp, pate" },
            new Category { CategoryId = 14, CategoryName = "Chăm sóc cá nhân", Description = "Dầu gội, sữa tắm, kem đánh răng" },
            new Category { CategoryId = 15, CategoryName = "Vệ sinh nhà cửa", Description = "Nước rửa chén, bột giặt, giấy" });

        // 2. Seed 15 Customers
        var customers = modelBuilder.Entity<Customer>();
        customers.HasIndex(customer => customer.PhoneNumber).IsUnique();
        customers.Property(customer => customer.RewardPoints).HasDefaultValue(0);
        customers.Property(customer => customer.MembershipRank).HasDefaultValue("Chuẩn");
        customers.HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "Quận 1, TP. HCM", MembershipRank = "Vàng", RewardPoints = 150 },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "Quận 3, TP. HCM", MembershipRank = "Bạc", RewardPoints = 50 },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "Quận Gò Vấp, TP. HCM", MembershipRank = "Chuẩn", RewardPoints = 10 },
            new Customer { CustomerId = 4, CustomerName = "Nguyễn Ngọc Mai", PhoneNumber = "0900000101", Address = "Khu phố 1, An Phước", MembershipRank = "Chuẩn", RewardPoints = 25 },
            new Customer { CustomerId = 5, CustomerName = "Trần Minh Khang", PhoneNumber = "0900000102", Address = "Khu phố 2, An Phước", MembershipRank = "Bạc", RewardPoints = 80 },
            new Customer { CustomerId = 6, CustomerName = "Lê Thị Thanh Hà", PhoneNumber = "0900000103", Address = "Khu phố 3, An Phước", MembershipRank = "Vàng", RewardPoints = 230 },
            new Customer { CustomerId = 7, CustomerName = "Phạm Quốc Bảo", PhoneNumber = "0900000104", Address = "Khu phố 1, An Phước", MembershipRank = "Chuẩn", RewardPoints = 32 },
            new Customer { CustomerId = 8, CustomerName = "Võ Ngọc Lan", PhoneNumber = "0900000105", Address = "Khu phố 4, An Phước", MembershipRank = "Bạch Kim", RewardPoints = 620 },
            new Customer { CustomerId = 9, CustomerName = "Đặng Hoàng Nam", PhoneNumber = "0900000106", Address = "Khu phố 2, An Phước", MembershipRank = "Bạc", RewardPoints = 115 },
            new Customer { CustomerId = 10, CustomerName = "Bùi Thị Thu", PhoneNumber = "0900000107", Address = "Khu phố 3, An Phước", MembershipRank = "Chuẩn", RewardPoints = 15 },
            new Customer { CustomerId = 11, CustomerName = "Đỗ Minh Tâm", PhoneNumber = "0900000108", Address = "Khu phố 4, An Phước", MembershipRank = "Vàng", RewardPoints = 280 },
            new Customer { CustomerId = 12, CustomerName = "Hồ Anh Thư", PhoneNumber = "0900000109", Address = "Khu phố 1, An Phước", MembershipRank = "Bạc", RewardPoints = 95 },
            new Customer { CustomerId = 13, CustomerName = "Ngô Văn Huy", PhoneNumber = "0900000110", Address = "Khu phố 2, An Phước", MembershipRank = "Chuẩn", RewardPoints = 45 },
            new Customer { CustomerId = 14, CustomerName = "Dương Khánh Linh", PhoneNumber = "0900000111", Address = "Khu phố 3, An Phước", MembershipRank = "Vàng", RewardPoints = 310 },
            new Customer { CustomerId = 15, CustomerName = "Phan Đức Long", PhoneNumber = "0900000112", Address = "Khu phố 4, An Phước", MembershipRank = "Bạch Kim", RewardPoints = 550 });

        // 3. Seed 15 Users
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin01", FullName = "Nguyễn Quản Trị", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==" },
            new User { UserId = 2, Username = "admin02", FullName = "Trần Giám Đốc", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEAwdoSIUGbjxL8K9T1tk/xMJoLAtYSFFjj3N7WxEnG9Wr+OVwY3ofE5cVmS6oisqNA==" },
            new User { UserId = 3, Username = "cashier01", FullName = "Lê Thu Ngân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEO2UA2+wVgsGYK1jUsbeemYyElugB/0fbdlpk4Bmg0czIgEJ9HoxE9zkK8CTFvIrWQ==" },
            new User { UserId = 4, Username = "cashier02", FullName = "Phạm Bán Hàng", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEE7GKiPDNUTkj7H8dyh0/5/wiRiRRkRMyJpc4SR6jxgF+gT6yik+bJaDb2Jb8VuZTg==" },
            new User { UserId = 5, Username = "cashier03", FullName = "Hoàng Thu Ngân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEKKQPgNyAu3aQTuFJ4yuuDnqlyk8JjJMIqyxy9YVhfRDkIE0/tY9xbJYzzN6+eAE2g==" },
            new User { UserId = 6, Username = "cashier04", FullName = "Vũ Thị Quầy", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEJOjnzH5R2MRVeWC3AWydA+xVbwp7xRUrEFNNX/w1q4XVonYKvi9uxPCyAy8ZXF6yg==" },
            new User { UserId = 7, Username = "cashier05", FullName = "Đỗ Bán Lẻ", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEO4KhKxuoNqDEmJiuXlvtpnq2AurChVXUCiU8+vkQGRfrCa2PTzL8PckmTtvEYxp3Q==" },
            new User { UserId = 8, Username = "ware01", FullName = "Ngô Quản Kho", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEIENpCJuSmKscHbR+TdmalXYftS+dpaVWoDGZ8pHPuncxF1hAmYY246fxZa7+Ir8Bg==" },
            new User { UserId = 9, Username = "ware02", FullName = "Bùi Kiểm Kê", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFx2OLebyoiiFvENSHowV9MayTQ180ERmmpBcCKfuw6/mQhQc+LlWYgfx7OPSW1rpg==" },
            new User { UserId = 10, Username = "ware03", FullName = "Dương Thủ Kho", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEGgM+1cjQsIl8QnFqhA116nCxSR0/7ZX91z7JMf080cuLbsUHfdrIG+el4X0Llfklg==" },
            new User { UserId = 11, Username = "ware04", FullName = "Lý Nhập Hàng", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEK36N424EBWcKBRfeb503ArzyDyl8QoQh7dsS1cCUxJh089iUVQG2zDn9nW3QTbIUg==" },
            new User { UserId = 12, Username = "admin_backup", FullName = "Đặng Hỗ Trợ", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==" },
            new User { UserId = 13, Username = "cashier06", FullName = "Hồ Ca Chiều", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEJPOOiD6B1Ma7GNBJBP/RFviR0ACo09MIItKPfMDvQ1qO1zZ5GiB2oyYFAcJjX/QZQ==" },
            new User { UserId = 14, Username = "ware05", FullName = "Trương Vận Chuyển", Role = "Warehouse", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPQgOCNtPgRrvr1zWgw9Hu7oMr/MsocyGUh9qEK55hqjCJrUC2iOXH4Ms9PFiIE6XQ==" },
            new User { UserId = 15, Username = "supervisor", FullName = "Mai Giám Sát", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAELEStA3LhvEbfeeD1Lf8PuQDNFEIL5UbfXAzzp1Je37UzABkasOGswKAv7ojK2IyRg==" });

        // 4. Seed 15 Products
        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "8930000000019", ProductName = "Bánh quy bơ 150g", CategoryId = 1, Price = 24000m, StockQuantity = 90 },
            new Product { ProductId = 2, Barcode = "8930000000026", ProductName = "Nước cam ép 330ml", CategoryId = 2, Price = 12000m, StockQuantity = 120 },
            new Product { ProductId = 3, Barcode = "8930000000033", ProductName = "Sữa tươi tiệt trùng 180ml", CategoryId = 3, Price = 8500m, StockQuantity = 180 },
            new Product { ProductId = 4, Barcode = "8930000000040", ProductName = "Mì tôm chua cay 75g", CategoryId = 4, Price = 4500m, StockQuantity = 240 },
            new Product { ProductId = 5, Barcode = "8930000000057", ProductName = "Dầu ăn thực vật 1 lít", CategoryId = 5, Price = 49000m, StockQuantity = 65 },
            new Product { ProductId = 6, Barcode = "8930000000064", ProductName = "Cải ngọt 500g", CategoryId = 6, Price = 14000m, StockQuantity = 40 },
            new Product { ProductId = 7, Barcode = "8930000000071", ProductName = "Chuối cau 1kg", CategoryId = 7, Price = 25000m, StockQuantity = 35 },
            new Product { ProductId = 8, Barcode = "8930000000088", ProductName = "Thịt nạc heo 500g", CategoryId = 8, Price = 79000m, StockQuantity = 25 },
            new Product { ProductId = 9, Barcode = "8930000000095", ProductName = "Tôm thẻ 500g", CategoryId = 9, Price = 95000m, StockQuantity = 20 },
            new Product { ProductId = 10, Barcode = "8930000000101", ProductName = "Trứng gà 10 quả", CategoryId = 10, Price = 32000m, StockQuantity = 45 },
            new Product { ProductId = 11, Barcode = "8930000000118", ProductName = "Gạo thơm 5kg", CategoryId = 11, Price = 105000m, StockQuantity = 55 },
            new Product { ProductId = 12, Barcode = "8930000000125", ProductName = "Cá viên đông lạnh 500g", CategoryId = 12, Price = 39000m, StockQuantity = 60 },
            new Product { ProductId = 13, Barcode = "8930000000132", ProductName = "Cá mòi sốt cà 155g", CategoryId = 13, Price = 19000m, StockQuantity = 90 },
            new Product { ProductId = 14, Barcode = "8930000000149", ProductName = "Kem đánh răng bạc hà 180g", CategoryId = 14, Price = 35000m, StockQuantity = 45 },
            new Product { ProductId = 15, Barcode = "8930000000156", ProductName = "Nước rửa chén chanh 750ml", CategoryId = 15, Price = 28000m, StockQuantity = 70 });

        // 5. Seed 15 Orders
        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, OrderCode = "AP-20261219-001", CreatedDate = new DateTime(2026, 12, 19, 8, 0, 0), CashierUsername = "cashier01", CustomerId = 1, TotalItems = 2, FinalAmount = 48000m, RewardPoints = 4 },
            new Order { OrderId = 2, OrderCode = "AP-20261219-002", CreatedDate = new DateTime(2026, 12, 19, 8, 30, 0), CashierUsername = "cashier02", CustomerId = 2, TotalItems = 3, FinalAmount = 36000m, RewardPoints = 3 },
            new Order { OrderId = 3, OrderCode = "AP-20261219-003", CreatedDate = new DateTime(2026, 12, 19, 9, 0, 0), CashierUsername = "cashier03", CustomerId = 3, TotalItems = 6, FinalAmount = 51000m, RewardPoints = 5 },
            new Order { OrderId = 4, OrderCode = "AP-20261219-004", CreatedDate = new DateTime(2026, 12, 19, 9, 30, 0), CashierUsername = "cashier04", CustomerId = 4, TotalItems = 5, FinalAmount = 22500m, RewardPoints = 2 },
            new Order { OrderId = 5, OrderCode = "AP-20261219-005", CreatedDate = new DateTime(2026, 12, 19, 10, 0, 0), CashierUsername = "cashier05", CustomerId = 5, TotalItems = 1, FinalAmount = 49000m, RewardPoints = 4 },
            new Order { OrderId = 6, OrderCode = "AP-20261219-006", CreatedDate = new DateTime(2026, 12, 19, 10, 30, 0), CashierUsername = "cashier06", CustomerId = 6, TotalItems = 2, FinalAmount = 28000m, RewardPoints = 2 },
            new Order { OrderId = 7, OrderCode = "AP-20261219-007", CreatedDate = new DateTime(2026, 12, 19, 11, 0, 0), CashierUsername = "cashier06", CustomerId = 7, TotalItems = 2, FinalAmount = 50000m, RewardPoints = 5 },
            new Order { OrderId = 8, OrderCode = "AP-20261219-008", CreatedDate = new DateTime(2026, 12, 19, 11, 30, 0), CashierUsername = "cashier01", CustomerId = 8, TotalItems = 1, FinalAmount = 79000m, RewardPoints = 7 },
            new Order { OrderId = 9, OrderCode = "AP-20261219-009", CreatedDate = new DateTime(2026, 12, 19, 12, 0, 0), CashierUsername = "cashier02", CustomerId = 9, TotalItems = 1, FinalAmount = 95000m, RewardPoints = 9 },
            new Order { OrderId = 10, OrderCode = "AP-20261219-010", CreatedDate = new DateTime(2026, 12, 19, 12, 30, 0), CashierUsername = "cashier03", CustomerId = 10, TotalItems = 2, FinalAmount = 64000m, RewardPoints = 6 },
            new Order { OrderId = 11, OrderCode = "AP-20261219-011", CreatedDate = new DateTime(2026, 12, 19, 13, 0, 0), CashierUsername = "cashier04", CustomerId = 11, TotalItems = 1, FinalAmount = 105000m, RewardPoints = 10 },
            new Order { OrderId = 12, OrderCode = "AP-20261219-012", CreatedDate = new DateTime(2026, 12, 19, 13, 30, 0), CashierUsername = "cashier05", CustomerId = 12, TotalItems = 2, FinalAmount = 78000m, RewardPoints = 7 },
            new Order { OrderId = 13, OrderCode = "AP-20261219-013", CreatedDate = new DateTime(2026, 12, 19, 14, 0, 0), CashierUsername = "cashier06", CustomerId = 13, TotalItems = 3, FinalAmount = 57000m, RewardPoints = 5 },
            new Order { OrderId = 14, OrderCode = "AP-20261219-014", CreatedDate = new DateTime(2026, 12, 19, 14, 30, 0), CashierUsername = "cashier06", CustomerId = 14, TotalItems = 1, FinalAmount = 35000m, RewardPoints = 3 },
            new Order { OrderId = 15, OrderCode = "AP-20261219-015", CreatedDate = new DateTime(2026, 12, 19, 15, 0, 0), CashierUsername = "cashier01", CustomerId = 15, TotalItems = 2, FinalAmount = 56000m, RewardPoints = 5 });

        // 6. Seed 15 OrderDetails
        modelBuilder.Entity<OrderDetail>().HasData(
            new OrderDetail { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 24000m, LineTotal = 48000m },
            new OrderDetail { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 3, UnitPrice = 12000m, LineTotal = 36000m },
            new OrderDetail { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 6, UnitPrice = 8500m, LineTotal = 51000m },
            new OrderDetail { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 5, UnitPrice = 4500m, LineTotal = 22500m },
            new OrderDetail { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 1, UnitPrice = 49000m, LineTotal = 49000m },
            new OrderDetail { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 2, UnitPrice = 14000m, LineTotal = 28000m },
            new OrderDetail { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 2, UnitPrice = 25000m, LineTotal = 50000m },
            new OrderDetail { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 1, UnitPrice = 79000m, LineTotal = 79000m },
            new OrderDetail { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 1, UnitPrice = 95000m, LineTotal = 95000m },
            new OrderDetail { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 2, UnitPrice = 32000m, LineTotal = 64000m },
            new OrderDetail { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1, UnitPrice = 105000m, LineTotal = 105000m },
            new OrderDetail { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 2, UnitPrice = 39000m, LineTotal = 78000m },
            new OrderDetail { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 3, UnitPrice = 19000m, LineTotal = 57000m },
            new OrderDetail { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 1, UnitPrice = 35000m, LineTotal = 35000m },
            new OrderDetail { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 2, UnitPrice = 28000m, LineTotal = 56000m });
    }
}
