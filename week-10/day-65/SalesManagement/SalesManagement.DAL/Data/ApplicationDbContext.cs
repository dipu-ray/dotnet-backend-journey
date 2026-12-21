
using Microsoft.EntityFrameworkCore;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =====================================
        // DbSets
        // =====================================

        public DbSet<Product> Products { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetails> SaleDetails { get; set; }

        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetail> PurchaseDetails { get; set; }
        public DbSet<PurchasePayment> PurchasePayments { get; set; }

        public DbSet<SalePayment> SalePayments { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }
        public DbSet<SaleReturnDetail> SaleReturnDetails { get; set; }

        public DbSet<CustomerCreditTransaction> CustomerCreditTransactions { get; set; }
        public DbSet<SupplierCreditTransaction> SupplierCreditTransactions { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Unit> Units { get; set; }

        // Inventory
        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // =====================================
            // Customer Configuration
            // =====================================

            modelBuilder.Entity<Customer>()
                .Property(c => c.OpeningBalance)
                .HasPrecision(18, 2);


            // =====================================
            // Supplier Configuration
            // =====================================

            modelBuilder.Entity<Supplier>()
                .Property(s => s.OpeningBalance)
                .HasPrecision(18, 2);


            // =====================================
            // Product Configuration
            // =====================================

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.PurchasePrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.SellingPrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.StockQuantity)
                    .HasPrecision(18, 2);

                entity.HasOne(p => p.Category)
                    .WithMany(c => c.Products)
                    .HasForeignKey(p => p.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Unit)
                    .WithMany(u => u.Products)
                    .HasForeignKey(p => p.UnitId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Category Configuration
            // =====================================

            modelBuilder.Entity<Category>(entity =>
            {
                entity.Property(c => c.Name)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .IsRequired(false);

                entity.HasData(
                    new Category
                    {
                        Id = 1,
                        Name = "Electronics",
                        Description = "Electronic devices and accessories",
                        IsActive = true
                    }
                );
            });


            // =====================================
            // Unit Configuration
            // =====================================

            modelBuilder.Entity<Unit>(entity =>
            {
                entity.Property(u => u.Name)
                    .IsRequired();

                entity.Property(u => u.ShortName)
                    .IsRequired();

                entity.HasData(
                    new Unit
                    {
                        Id = 1,
                        Name = "Piece",
                        ShortName = "pcs",
                        IsActive = true
                    }
                );
            });


            // =====================================
            // Inventory Transaction Configuration
            // =====================================

            modelBuilder.Entity<InventoryTransaction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.QuantityChange)
                    .HasPrecision(18, 2);

                entity.Property(x => x.PreviousStock)
                    .HasPrecision(18, 2);

                entity.Property(x => x.NewStock)
                    .HasPrecision(18, 2);

                entity.Property(x => x.Remarks)
                    .HasMaxLength(500);

                entity.Property(x => x.TransactionDate)
                    .IsRequired();

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Sale Configuration
            // =====================================

            modelBuilder.Entity<Sale>()
                .Property(s => s.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Sale>()
                .Property(s => s.CancellationReason)
                .HasMaxLength(500);


            // =====================================
            // SaleDetails Configuration
            // =====================================

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // Purchase Configuration
            // =====================================

            modelBuilder.Entity<Purchase>()
                .Property(p => p.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.Discount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.NetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.PaidAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.CancellationReason)
                .HasMaxLength(500);


            // =====================================
            // PurchaseDetail Configuration
            // =====================================

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetail>()
                .Property(pd => pd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // PurchasePayment Configuration
            // =====================================

            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Notes)
                .HasMaxLength(500);


            // =====================================
            // SalePayment Configuration
            // =====================================

            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Notes)
                .HasMaxLength(500);


            // =====================================
            // SaleReturn Configuration
            // =====================================

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.TotalReturnAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.ReturnReason)
                .HasMaxLength(500);


            // =====================================
            // SaleReturnDetail Configuration
            // =====================================

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetail>()
                .Property(srd => srd.TotalPrice)
                .HasPrecision(18, 2);


            // =====================================
            // CustomerCreditTransaction
            // =====================================

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Description)
                .HasMaxLength(500);


            // =====================================
            // SupplierCreditTransaction
            // =====================================

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Description)
                .HasMaxLength(500);


            // =====================================
            // Existing Foreign Key Relationships
            // =====================================

            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Purchase>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<PurchaseDetail>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pd => pd.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<PurchaseDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<PurchasePayment>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pp => pp.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SalePayment>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sp => sp.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SaleReturn>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sr => sr.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleDetails>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(srd => srd.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(cct => cct.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(cct => cct.SaleReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(sct => sct.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(sct => sct.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);


            // =====================================
            // Database Default Values
            // =====================================

            modelBuilder.Entity<Sale>()
                .Property(s => s.PaidAmount)
                .HasDefaultValue(0m);

            modelBuilder.Entity<Sale>()
                .Property(s => s.Status)
                .HasDefaultValue(1);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.Status)
                .HasDefaultValue(1);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.TransactionType)
                .HasDefaultValue(1);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.TransactionType)
                .HasDefaultValue(1);
        }
    }
}
