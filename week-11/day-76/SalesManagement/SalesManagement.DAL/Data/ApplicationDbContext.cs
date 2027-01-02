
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

        public DbSet<PurchaseReturn> PurchaseReturns { get; set; }
        public DbSet<PurchaseReturnDetail> PurchaseReturnDetails { get; set; }

        public DbSet<SalePayment> SalePayments { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }
        public DbSet<SaleReturnDetail> SaleReturnDetails { get; set; }

        public DbSet<CustomerCreditTransaction> CustomerCreditTransactions { get; set; }
        public DbSet<CustomerFinancialTransaction> CustomerFinancialTransactions { get; set; }

        // Customer Advance Wallet
        public DbSet<CustomerAdvanceTransaction> CustomerAdvanceTransactions { get; set; }
        public DbSet<SaleAdvanceAdjustment> SaleAdvanceAdjustments { get; set; }
        public DbSet<SaleCancellation> SaleCancellations { get; set; }

        public DbSet<SupplierCreditTransaction> SupplierCreditTransactions { get; set; }
        public DbSet<SupplierLedgerAdjustment> SupplierLedgerAdjustments { get; set; }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Unit> Units { get; set; }

        public DbSet<InventoryTransaction> InventoryTransactions { get; set; }
        public DbSet<InventoryMovement> InventoryMovements { get; set; }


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
            // Supplier Ledger Adjustment
            // =====================================

            modelBuilder.Entity<SupplierLedgerAdjustment>(entity =>
            {
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Amount)
                    .HasPrecision(18, 2);

                entity.Property(e => e.ReferenceNumber)
                    .HasMaxLength(100);

                entity.Property(e => e.Description)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(e => e.TransactionDate)
                    .IsRequired();

                entity.HasOne<Supplier>()
                    .WithMany()
                    .HasForeignKey(e => e.SupplierId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Product Configuration
            // =====================================

            modelBuilder.Entity<Product>(entity =>
            {
                entity.Property(p => p.ProductCode)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(p => p.ProductCode)
                    .IsUnique();

                entity.Property(p => p.PurchasePrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.SellingPrice)
                    .HasPrecision(18, 2);

                entity.Property(p => p.StockQuantity)
                    .HasPrecision(18, 2);

                entity.Property(p => p.DamagedStockQuantity)
                    .HasPrecision(18, 2)
                    .HasDefaultValue(0m);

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
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(c => c.Description)
                    .HasMaxLength(500)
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
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(u => u.ShortName)
                    .HasMaxLength(20)
                    .IsRequired();

                entity.HasIndex(u => u.Name)
                    .IsUnique();

                entity.HasIndex(u => u.ShortName)
                    .IsUnique();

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

                entity.Property(x => x.StockType)
                    .HasDefaultValue(InventoryStockType.Sellable);

                entity.Property(x => x.Remarks)
                    .HasMaxLength(500);

                entity.Property(x => x.TransactionDate)
                    .IsRequired();

                entity.HasOne(x => x.Product)
                    .WithMany()
                    .HasForeignKey(x => x.ProductId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasIndex(x => x.InventoryMovementId);

                entity.HasOne(x => x.InventoryMovement)
                    .WithMany(x => x.Transactions)
                    .HasForeignKey(x => x.InventoryMovementId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Inventory Movement Configuration
            // =====================================

            modelBuilder.Entity<InventoryMovement>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.MovementType)
                    .IsRequired();

                entity.Property(x => x.MovementDate)
                    .IsRequired();

                entity.Property(x => x.Reason)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Notes)
                    .HasMaxLength(500);

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.HasIndex(x => new
                {
                    x.MovementType,
                    x.MovementDate
                });
            });



            // =====================================
            // Sale Configuration
            // =====================================

            modelBuilder.Entity<Sale>(entity =>
            {
                entity.Property(s => s.InvoiceNumber)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(s => s.InvoiceNumber)
                    .IsUnique();

                entity.Property(s => s.TotalAmount)
                    .HasPrecision(18, 2);

                entity.Property(s => s.Discount)
                    .HasPrecision(18, 2);

                entity.Property(s => s.NetAmount)
                    .HasPrecision(18, 2);

                entity.Property(s => s.PaidAmount)
                    .HasPrecision(18, 2);

                entity.Property(s => s.CancellationReason)
                    .HasMaxLength(500);
            });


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

            modelBuilder.Entity<Purchase>(entity =>
            {
                entity.Property(p => p.InvoiceNumber)
                    .HasMaxLength(50)
                    .IsRequired();

                entity.HasIndex(p => p.InvoiceNumber)
                    .IsUnique();

                entity.Property(p => p.TotalAmount)
                    .HasPrecision(18, 2);

                entity.Property(p => p.Discount)
                    .HasPrecision(18, 2);

                entity.Property(p => p.NetAmount)
                    .HasPrecision(18, 2);

                entity.Property(p => p.PaidAmount)
                    .HasPrecision(18, 2);

                entity.Property(p => p.AdvanceAdjustedAmount)
                    .HasPrecision(18, 2);

                entity.Property(p => p.CancellationReason)
                    .HasMaxLength(500);
            });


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
            // PurchaseReturn Configuration
            // =====================================

            modelBuilder.Entity<PurchaseReturn>(entity =>
            {
                entity.HasKey(pr => pr.Id);

                entity.Property(pr => pr.TotalReturnAmount)
                    .HasPrecision(18, 2);

                entity.Property(pr => pr.ReturnReason)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(pr => pr.Notes)
                    .HasMaxLength(500);

                entity.Property(pr => pr.DueAdjustedAmount)
                    .HasPrecision(18, 2);
            });


            // =====================================
            // PurchaseReturnDetail Configuration
            // =====================================

            modelBuilder.Entity<PurchaseReturnDetail>(entity =>
            {
                entity.HasKey(prd => prd.Id);

                entity.Property(prd => prd.Quantity)
                    .HasPrecision(18, 2);

                entity.Property(prd => prd.UnitPrice)
                    .HasPrecision(18, 2);

                entity.Property(prd => prd.TotalPrice)
                    .HasPrecision(18, 2);
            });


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

            modelBuilder.Entity<SaleReturn>(entity =>
            {
                entity.Property(sr => sr.TotalReturnAmount)
                    .HasPrecision(18, 2);

                entity.Property(sr => sr.ReturnReason)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(sr => sr.Notes)
                    .HasMaxLength(500);
            });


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
            // Customer Financial Transaction
            // =====================================

            modelBuilder.Entity<CustomerFinancialTransaction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.ReferenceNumber)
                    .HasMaxLength(100);

                entity.Property(x => x.Description)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(x => x.TransactionDate)
                    .IsRequired();

                entity.HasOne<Customer>()
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Customer Advance Transaction
            // =====================================

            modelBuilder.Entity<CustomerAdvanceTransaction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.ReferenceNumber)
                    .HasMaxLength(100);

                entity.Property(x => x.Description)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(x => x.TransactionDate)
                    .IsRequired();

                entity.HasIndex(x => new
                {
                    x.CustomerId,
                    x.TransactionDate
                });

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Sale)
                    .WithMany()
                    .HasForeignKey(x => x.SaleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.SaleReturn)
                    .WithMany()
                    .HasForeignKey(x => x.SaleReturnId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.SaleCancellation)
                    .WithMany()
                    .HasForeignKey(x => x.SaleCancellationId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Sale Advance Adjustment
            // =====================================

            modelBuilder.Entity<SaleAdvanceAdjustment>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Amount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.CreatedAt)
                    .IsRequired();

                entity.HasIndex(x => new
                {
                    x.SaleId,
                    x.CustomerAdvanceTransactionId
                }).IsUnique();

                entity.HasOne(x => x.Sale)
                    .WithMany()
                    .HasForeignKey(x => x.SaleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.CustomerAdvanceTransaction)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerAdvanceTransactionId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // Sale Cancellation
            // =====================================

            modelBuilder.Entity<SaleCancellation>(entity =>
            {
                entity.HasKey(x => x.Id);

                // One cancellation record per Sale
                entity.HasIndex(x => x.SaleId)
                    .IsUnique();

                entity.Property(x => x.ExternalPaidAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.RefundAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.CancellationFee)
                    .HasPrecision(18, 2);

                entity.Property(x => x.CustomerCreditAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.RestoredAdvanceAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.VoidedDueAmount)
                    .HasPrecision(18, 2);

                entity.Property(x => x.Reason)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(x => x.CancelledAt)
                    .IsRequired();

                entity.HasOne(x => x.Sale)
                    .WithMany()
                    .HasForeignKey(x => x.SaleId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(x => x.Customer)
                    .WithMany()
                    .HasForeignKey(x => x.CustomerId)
                    .OnDelete(DeleteBehavior.Restrict);
            });


            // =====================================
            // SupplierCreditTransaction
            // =====================================

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Description)
                .HasMaxLength(500);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<PurchaseReturn>()
                .WithMany()
                .HasForeignKey(sct => sct.PurchaseReturnId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================
            // Foreign Key Relationships
            // =====================================

            // Customer -> Sale
            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale -> SaleDetails
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product -> SaleDetails
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supplier -> Purchase
            modelBuilder.Entity<Purchase>()
                .HasOne(p => p.Supplier)
                .WithMany(s => s.Purchases)
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase -> PurchaseDetail
            modelBuilder.Entity<PurchaseDetail>()
                .HasOne(pd => pd.Purchase)
                .WithMany(p => p.PurchaseDetails)
                .HasForeignKey(pd => pd.PurchaseId)
                .OnDelete(DeleteBehavior.Cascade);

            // Product -> PurchaseDetail
            modelBuilder.Entity<PurchaseDetail>()
                .HasOne(pd => pd.Product)
                .WithMany(p => p.PurchaseDetails)
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase -> PurchaseReturn
            modelBuilder.Entity<PurchaseReturn>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pr => pr.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);

            // PurchaseReturn -> PurchaseReturnDetail
            modelBuilder.Entity<PurchaseReturnDetail>()
                .HasOne<PurchaseReturn>()
                .WithMany()
                .HasForeignKey(prd => prd.PurchaseReturnId)
                .OnDelete(DeleteBehavior.Cascade);

            // PurchaseDetail -> PurchaseReturnDetail
            modelBuilder.Entity<PurchaseReturnDetail>()
                .HasOne<PurchaseDetail>()
                .WithMany()
                .HasForeignKey(prd => prd.PurchaseDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product -> PurchaseReturnDetail
            modelBuilder.Entity<PurchaseReturnDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(prd => prd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase -> PurchasePayment
            modelBuilder.Entity<PurchasePayment>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pp => pp.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale -> SalePayment
            modelBuilder.Entity<SalePayment>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sp => sp.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // Sale -> SaleReturn
            modelBuilder.Entity<SaleReturn>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sr => sr.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // SaleReturn -> SaleReturnDetail
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleReturnId)
                .OnDelete(DeleteBehavior.Cascade);

            // SaleDetails -> SaleReturnDetail
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<SaleDetails>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            // Product -> SaleReturnDetail
            modelBuilder.Entity<SaleReturnDetail>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(srd => srd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // Customer -> CustomerCreditTransaction
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(cct => cct.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            // SaleReturn -> CustomerCreditTransaction
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(cct => cct.SaleReturnId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supplier -> SupplierCreditTransaction
            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(sct => sct.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // Purchase -> SupplierCreditTransaction
            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(sct => sct.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);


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
