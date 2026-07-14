using BuilderManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<Site> Sites { get; set; }
    public DbSet<WorkProgress> WorkProgresses { get; set; }
    public DbSet<MaterialUsage> MaterialUsages { get; set; }
    public DbSet<Contractor> Contractors { get; set; }
    public DbSet<Worker> Workers { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<MaterialItem> MaterialItems { get; set; }
    public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
    public DbSet<PurchaseOrder> PurchaseOrders { get; set; }
    public DbSet<Expense> Expenses { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Flat> Flats { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Installment> Installments { get; set; }
    public DbSet<Receipt> Receipts { get; set; }
    public DbSet<Document> Documents { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Seeding default Admin user
        modelBuilder.Entity<User>().HasData(new User 
        {
            Id = 1,
            Username = "admin",
            PasswordHash = "admin123", // In a real app, hash this!
            Role = "Admin"
        });
    }
}
