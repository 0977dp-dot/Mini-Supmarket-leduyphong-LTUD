using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data.Seeders;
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
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>()
            .HasIndex(category => category.CategoryName)
            .IsUnique();

        var products = modelBuilder.Entity<Product>();
        products.HasIndex(product => product.Barcode).IsUnique();
        products.Property(product => product.Unit).HasDefaultValue("Cái");
        products.ToTable(table =>
        {
            table.HasCheckConstraint("CK_Products_CostPrice", "[CostPrice] >= 0");
            table.HasCheckConstraint("CK_Products_SellingPrice", "[SellingPrice] >= 0");
            table.HasCheckConstraint("CK_Products_StockQuantity", "[StockQuantity] >= 0");
        });
        products
            .HasOne(product => product.Category)
            .WithMany(category => category.Products)
            .HasForeignKey(product => product.CategoryId)
            .OnDelete(DeleteBehavior.NoAction);

        var customers = modelBuilder.Entity<Customer>();
        customers.HasIndex(customer => customer.PhoneNumber).IsUnique();
        customers.Property(customer => customer.RewardPoints).HasDefaultValue(0);
        customers.Property(customer => customer.MembershipRank).HasDefaultValue("Chuẩn");

        var users = modelBuilder.Entity<User>();
        users.HasIndex(user => user.Username).IsUnique();
        users.Property(user => user.IsActive).HasDefaultValue(true);

        var orders = modelBuilder.Entity<Order>();
        orders.HasIndex(order => order.OrderCode).IsUnique();
        orders.Property(order => order.CreatedDate).HasDefaultValueSql("GETDATE()");
        orders.Property(order => order.RewardPoints).HasDefaultValue(0);
        orders.HasOne(order => order.Customer)
            .WithMany()
            .HasForeignKey(order => order.CustomerId)
            .OnDelete(DeleteBehavior.NoAction);

        var details = modelBuilder.Entity<OrderDetail>();
        details.ToTable(table =>
        {
            table.HasCheckConstraint("CK_OrderDetails_Quantity", "[Quantity] > 0");
            table.HasCheckConstraint("CK_OrderDetails_LineTotal", "[LineTotal] = [Quantity] * [UnitPrice]");
        });
        details.HasOne(detail => detail.Order)
            .WithMany(order => order.OrderDetails)
            .HasForeignKey(detail => detail.OrderId)
            .OnDelete(DeleteBehavior.NoAction);
        details.HasOne(detail => detail.Product)
            .WithMany()
            .HasForeignKey(detail => detail.ProductId)
            .OnDelete(DeleteBehavior.NoAction);

        DatabaseSeeder.Seed(modelBuilder);
    }
}
