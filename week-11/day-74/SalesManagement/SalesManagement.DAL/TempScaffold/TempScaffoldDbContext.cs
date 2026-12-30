using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using SalesManagement.DAL.TempScaffold.Entities;

namespace SalesManagement.DAL.TempScaffold;

public partial class TempScaffoldDbContext : DbContext
{
    public TempScaffoldDbContext(DbContextOptions<TempScaffoldDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<CustomerCreditTransaction> CustomerCreditTransactions { get; set; }

    public virtual DbSet<Product> Products { get; set; }

    public virtual DbSet<Purchase> Purchases { get; set; }

    public virtual DbSet<PurchaseDetail> PurchaseDetails { get; set; }

    public virtual DbSet<PurchasePayment> PurchasePayments { get; set; }

    public virtual DbSet<Sale> Sales { get; set; }

    public virtual DbSet<SaleDetail> SaleDetails { get; set; }

    public virtual DbSet<SalePayment> SalePayments { get; set; }

    public virtual DbSet<SaleReturn> SaleReturns { get; set; }

    public virtual DbSet<SaleReturnDetail> SaleReturnDetails { get; set; }

    public virtual DbSet<Supplier> Suppliers { get; set; }

    public virtual DbSet<SupplierCreditTransaction> SupplierCreditTransactions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<CustomerCreditTransaction>(entity =>
        {
            entity.HasIndex(e => e.CustomerId, "IX_CustomerCreditTransactions_CustomerId");

            entity.HasIndex(e => e.SaleReturnId, "IX_CustomerCreditTransactions_SaleReturnId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.TransactionType).HasDefaultValue(1);

            entity.HasOne(d => d.Customer).WithMany(p => p.CustomerCreditTransactions)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SaleReturn).WithMany(p => p.CustomerCreditTransactions).HasForeignKey(d => d.SaleReturnId);
        });

        modelBuilder.Entity<Product>(entity =>
        {
            entity.Property(e => e.PurchasePrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.SellingPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.StockQuantity).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<Purchase>(entity =>
        {
            entity.HasIndex(e => e.SupplierId, "IX_Purchases_SupplierId");

            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NetAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasDefaultValue(1);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Supplier).WithMany(p => p.Purchases)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<PurchaseDetail>(entity =>
        {
            entity.HasIndex(e => e.ProductId, "IX_PurchaseDetails_ProductId");

            entity.HasIndex(e => e.PurchaseId, "IX_PurchaseDetails_PurchaseId");

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.PurchaseDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.Purchase).WithMany(p => p.PurchaseDetails)
                .HasForeignKey(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<PurchasePayment>(entity =>
        {
            entity.HasIndex(e => e.PurchaseId, "IX_PurchasePayments_PurchaseId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.Purchase).WithMany(p => p.PurchasePayments)
                .HasForeignKey(d => d.PurchaseId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Sale>(entity =>
        {
            entity.HasIndex(e => e.CustomerId, "IX_Sales_CustomerId");

            entity.Property(e => e.CancellationReason).HasMaxLength(500);
            entity.Property(e => e.Discount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.NetAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.PaidAmount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Status).HasDefaultValue(1);
            entity.Property(e => e.TotalAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Customer).WithMany(p => p.Sales).HasForeignKey(d => d.CustomerId);
        });

        modelBuilder.Entity<SaleDetail>(entity =>
        {
            entity.HasIndex(e => e.ProductId, "IX_SaleDetails_ProductId");

            entity.HasIndex(e => e.SaleId, "IX_SaleDetails_SaleId");

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.SaleDetails).HasForeignKey(d => d.ProductId);

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleDetails).HasForeignKey(d => d.SaleId);
        });

        modelBuilder.Entity<SalePayment>(entity =>
        {
            entity.HasIndex(e => e.SaleId, "IX_SalePayments_SaleId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Notes).HasMaxLength(500);

            entity.HasOne(d => d.Sale).WithMany(p => p.SalePayments)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<SaleReturn>(entity =>
        {
            entity.HasIndex(e => e.SaleId, "IX_SaleReturns_SaleId");

            entity.Property(e => e.ReturnReason).HasMaxLength(500);
            entity.Property(e => e.TotalReturnAmount).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Sale).WithMany(p => p.SaleReturns)
                .HasForeignKey(d => d.SaleId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<SaleReturnDetail>(entity =>
        {
            entity.HasIndex(e => e.ProductId, "IX_SaleReturnDetails_ProductId");

            entity.HasIndex(e => e.SaleDetailId, "IX_SaleReturnDetails_SaleDetailId");

            entity.HasIndex(e => e.SaleReturnId, "IX_SaleReturnDetails_SaleReturnId");

            entity.Property(e => e.Quantity).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.UnitPrice).HasColumnType("decimal(18, 2)");

            entity.HasOne(d => d.Product).WithMany(p => p.SaleReturnDetails)
                .HasForeignKey(d => d.ProductId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SaleDetail).WithMany(p => p.SaleReturnDetails)
                .HasForeignKey(d => d.SaleDetailId)
                .OnDelete(DeleteBehavior.ClientSetNull);

            entity.HasOne(d => d.SaleReturn).WithMany(p => p.SaleReturnDetails)
                .HasForeignKey(d => d.SaleReturnId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.Property(e => e.OpeningBalance).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<SupplierCreditTransaction>(entity =>
        {
            entity.HasIndex(e => e.PurchaseId, "IX_SupplierCreditTransactions_PurchaseId");

            entity.HasIndex(e => e.SupplierId, "IX_SupplierCreditTransactions_SupplierId");

            entity.Property(e => e.Amount).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.TransactionType).HasDefaultValue(1);

            entity.HasOne(d => d.Purchase).WithMany(p => p.SupplierCreditTransactions).HasForeignKey(d => d.PurchaseId);

            entity.HasOne(d => d.Supplier).WithMany(p => p.SupplierCreditTransactions)
                .HasForeignKey(d => d.SupplierId)
                .OnDelete(DeleteBehavior.ClientSetNull);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
