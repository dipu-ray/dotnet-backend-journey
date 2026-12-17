using Microsoft.EntityFrameworkCore;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Product> Products { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet<Sale> Sales { get; set; }

        public DbSet<SaleDetails> SaleDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Customer>()
                .Property(c => c.OpeningBalance)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId);

            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId);

            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId);

            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.TotalPrice)
                .HasPrecision(18, 2);
        }
    }
}