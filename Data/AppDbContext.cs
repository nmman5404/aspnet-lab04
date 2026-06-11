using MedicalSupplies.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace MedicalSupplies.Mvc.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Supply> Supplies => Set<Supply>();
    public DbSet<IssueTicket> IssueTickets => Set<IssueTicket>();
    public DbSet<IssueTicketItem> IssueTicketItems => Set<IssueTicketItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Seed Data (Dữ liệu mẫu ban đầu)
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Bảo hộ cá nhân" },
            new Category { Id = 2, Name = "Vật tư tiêu hao" },
            new Category { Id = 3, Name = "Sơ cứu" }
        );

        // Dùng new DateTime(...) thay vì DateTime.Now
        modelBuilder.Entity<Supply>().HasData(
            new Supply { Id = 1, Sku = "MED-MSK-01", Name = "Khẩu trang N95", CategoryId = 1, Supplier = "3M Medical", UnitPrice = 15000, Quantity = 500, MinStock = 100, LastUpdatedAt = new DateTime(2026, 1, 1) },
            new Supply { Id = 2, Sku = "MED-GLV-02", Name = "Găng tay y tế", CategoryId = 1, Supplier = "VGlove", UnitPrice = 85000, Quantity = 20, MinStock = 50, LastUpdatedAt = new DateTime(2026, 1, 1) },
            new Supply { Id = 3, Sku = "MED-SYR-03", Name = "Bơm tiêm 5ml", CategoryId = 2, Supplier = "Vinahankook", UnitPrice = 2000, Quantity = 1000, MinStock = 200, LastUpdatedAt = new DateTime(2026, 1, 1) }
        );
    }
}