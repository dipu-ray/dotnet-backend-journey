
using Microsoft.EntityFrameworkCore;
using SalesManagement.Model.Entities;
using SalesManagement.Model.Enums;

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
        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<SaleDetails> SaleDetails { get; set; }
        public DbSet<SaleReturn> SaleReturns { get; set; }
        public DbSet<SaleReturnDetails> SaleReturnDetails { get; set; }

        // SALE PAYMENTS
        public DbSet<SalePayment> SalePayments { get; set; }

        // CUSTOMER CREDIT TRANSACTIONS
        public DbSet<CustomerCreditTransaction> CustomerCreditTransactions { get; set; }

        // PURCHASE
        public DbSet<Purchase> Purchases { get; set; }
        public DbSet<PurchaseDetails> PurchaseDetails { get; set; }

        // PURCHASE PAYMENTS
        public DbSet<PurchasePayment> PurchasePayments { get; set; }

        // SUPPLIER CREDIT TRANSACTIONS
        public DbSet<SupplierCreditTransaction> SupplierCreditTransactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // CUSTOMER
            modelBuilder.Entity<Customer>()
                .Property(c => c.OpeningBalance)
                .HasPrecision(18, 2);

            // SUPPLIER
            modelBuilder.Entity<Supplier>()
                .Property(s => s.OpeningBalance)
                .HasPrecision(18, 2);

            // SALE RELATIONSHIPS
            modelBuilder.Entity<Sale>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(s => s.CustomerId);

            // SALE DETAILS RELATIONSHIPS
            modelBuilder.Entity<SaleDetails>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sd => sd.SaleId);

            modelBuilder.Entity<SaleDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(sd => sd.ProductId);

            // PRODUCT PRECISION
            modelBuilder.Entity<Product>()
                .Property(p => p.PurchasePrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.SellingPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Product>()
                .Property(p => p.StockQuantity)
                .HasPrecision(18, 2);

            // SALE PRECISION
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

            // SALE STATUS
            modelBuilder.Entity<Sale>()
                .Property(s => s.Status)
                .HasConversion<int>()
                .HasDefaultValue(SaleStatus.Completed)
                .HasSentinel(SaleStatus.Completed);

            modelBuilder.Entity<Sale>()
                .Property(s => s.CancellationReason)
                .HasMaxLength(500);

            // SALE DETAILS PRECISION
            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleDetails>()
                .Property(sd => sd.TotalPrice)
                .HasPrecision(18, 2);

            // SALE RETURN RELATIONSHIPS
            modelBuilder.Entity<SaleReturn>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sr => sr.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // SALE RETURN DETAILS RELATIONSHIPS
            modelBuilder.Entity<SaleReturnDetails>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleReturnId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleReturnDetails>()
                .HasOne<SaleDetails>()
                .WithMany()
                .HasForeignKey(srd => srd.SaleDetailId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SaleReturnDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(srd => srd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // SALE RETURN ENUMS
            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.PaymentMethod)
                .HasConversion<int>();

            modelBuilder.Entity<SaleReturnDetails>()
                .Property(srd => srd.Condition)
                .HasConversion<int>();

            // SALE RETURN PRECISION
            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.TotalReturnAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturn>()
                .Property(sr => sr.ReturnReason)
                .HasMaxLength(500);

            modelBuilder.Entity<SaleReturnDetails>()
                .Property(srd => srd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetails>()
                .Property(srd => srd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SaleReturnDetails>()
                .Property(srd => srd.TotalPrice)
                .HasPrecision(18, 2);

            // SALE PAYMENT RELATIONSHIP
            modelBuilder.Entity<SalePayment>()
                .HasOne<Sale>()
                .WithMany()
                .HasForeignKey(sp => sp.SaleId)
                .OnDelete(DeleteBehavior.Restrict);

            // SALE PAYMENT ENUM
            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.PaymentMethod)
                .HasConversion<int>();

            // SALE PAYMENT PRECISION
            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Amount)
                .HasPrecision(18, 2);

            // SALE PAYMENT NOTES
            modelBuilder.Entity<SalePayment>()
                .Property(sp => sp.Notes)
                .HasMaxLength(500);

            // CUSTOMER CREDIT TRANSACTION RELATIONSHIPS
            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<Customer>()
                .WithMany()
                .HasForeignKey(cct => cct.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .HasOne<SaleReturn>()
                .WithMany()
                .HasForeignKey(cct => cct.SaleReturnId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // CUSTOMER CREDIT TRANSACTION TYPE
            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.TransactionType)
                .HasConversion<int>()
                .HasDefaultValue(CustomerCreditTransactionType.Credit)
                .HasSentinel(CustomerCreditTransactionType.Credit);

            // CUSTOMER CREDIT TRANSACTION PRECISION
            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<CustomerCreditTransaction>()
                .Property(cct => cct.Description)
                .HasMaxLength(500);

            // PURCHASE RELATIONSHIPS
            modelBuilder.Entity<Purchase>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(p => p.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            // PURCHASE DETAILS RELATIONSHIPS
            modelBuilder.Entity<PurchaseDetails>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pd => pd.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PurchaseDetails>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(pd => pd.ProductId)
                .OnDelete(DeleteBehavior.Restrict);

            // PURCHASE PRECISION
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

            // PURCHASE STATUS
            modelBuilder.Entity<Purchase>()
                .Property(p => p.Status)
                .HasConversion<int>()
                .HasDefaultValue(PurchaseStatus.Completed)
                .HasSentinel(PurchaseStatus.Completed);

            modelBuilder.Entity<Purchase>()
                .Property(p => p.CancellationReason)
                .HasMaxLength(500);

            // PURCHASE DETAILS PRECISION
            modelBuilder.Entity<PurchaseDetails>()
                .Property(pd => pd.Quantity)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetails>()
                .Property(pd => pd.UnitPrice)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PurchaseDetails>()
                .Property(pd => pd.TotalPrice)
                .HasPrecision(18, 2);

            // PURCHASE PAYMENT RELATIONSHIP
            modelBuilder.Entity<PurchasePayment>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(pp => pp.PurchaseId)
                .OnDelete(DeleteBehavior.Restrict);

            // PURCHASE PAYMENT ENUM
            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.PaymentMethod)
                .HasConversion<int>();

            // PURCHASE PAYMENT PRECISION
            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Amount)
                .HasPrecision(18, 2);

            // PURCHASE PAYMENT NOTES
            modelBuilder.Entity<PurchasePayment>()
                .Property(pp => pp.Notes)
                .HasMaxLength(500);

            // SUPPLIER CREDIT TRANSACTION RELATIONSHIPS
            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Supplier>()
                .WithMany()
                .HasForeignKey(sct => sct.SupplierId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .HasOne<Purchase>()
                .WithMany()
                .HasForeignKey(sct => sct.PurchaseId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);

            // SUPPLIER CREDIT TRANSACTION TYPE
            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.TransactionType)
                .HasConversion<int>()
                .HasDefaultValue(SupplierCreditTransactionType.Credit)
                .HasSentinel(SupplierCreditTransactionType.Credit);

            // SUPPLIER CREDIT TRANSACTION PRECISION
            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SupplierCreditTransaction>()
                .Property(sct => sct.Description)
                .HasMaxLength(500);
        }
    }
}
