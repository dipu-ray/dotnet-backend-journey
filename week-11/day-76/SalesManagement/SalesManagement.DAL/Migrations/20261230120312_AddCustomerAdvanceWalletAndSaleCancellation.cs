using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddCustomerAdvanceWalletAndSaleCancellation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "SaleCancellations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    SettlementType = table.Column<int>(type: "int", nullable: false),
                    ExternalPaidAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RefundAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CancellationFee = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CustomerCreditAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    RestoredAdvanceAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    VoidedDueAmount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Reason = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CancelledAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleCancellations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleCancellations_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleCancellations_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "CustomerAdvanceTransactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    TransactionType = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    PaymentMethod = table.Column<int>(type: "int", nullable: true),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReferenceNumber = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SaleId = table.Column<int>(type: "int", nullable: true),
                    SaleReturnId = table.Column<int>(type: "int", nullable: true),
                    SaleCancellationId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CustomerAdvanceTransactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CustomerAdvanceTransactions_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerAdvanceTransactions_SaleCancellations_SaleCancellationId",
                        column: x => x.SaleCancellationId,
                        principalTable: "SaleCancellations",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerAdvanceTransactions_SaleReturns_SaleReturnId",
                        column: x => x.SaleReturnId,
                        principalTable: "SaleReturns",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_CustomerAdvanceTransactions_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SaleAdvanceAdjustments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SaleId = table.Column<int>(type: "int", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    CustomerAdvanceTransactionId = table.Column<int>(type: "int", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SaleAdvanceAdjustments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_SaleAdvanceAdjustments_CustomerAdvanceTransactions_CustomerAdvanceTransactionId",
                        column: x => x.CustomerAdvanceTransactionId,
                        principalTable: "CustomerAdvanceTransactions",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleAdvanceAdjustments_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SaleAdvanceAdjustments_Sales_SaleId",
                        column: x => x.SaleId,
                        principalTable: "Sales",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAdvanceTransactions_CustomerId_TransactionDate",
                table: "CustomerAdvanceTransactions",
                columns: new[] { "CustomerId", "TransactionDate" });

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAdvanceTransactions_SaleCancellationId",
                table: "CustomerAdvanceTransactions",
                column: "SaleCancellationId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAdvanceTransactions_SaleId",
                table: "CustomerAdvanceTransactions",
                column: "SaleId");

            migrationBuilder.CreateIndex(
                name: "IX_CustomerAdvanceTransactions_SaleReturnId",
                table: "CustomerAdvanceTransactions",
                column: "SaleReturnId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleAdvanceAdjustments_CustomerAdvanceTransactionId",
                table: "SaleAdvanceAdjustments",
                column: "CustomerAdvanceTransactionId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleAdvanceAdjustments_CustomerId",
                table: "SaleAdvanceAdjustments",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleAdvanceAdjustments_SaleId_CustomerAdvanceTransactionId",
                table: "SaleAdvanceAdjustments",
                columns: new[] { "SaleId", "CustomerAdvanceTransactionId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SaleCancellations_CustomerId",
                table: "SaleCancellations",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_SaleCancellations_SaleId",
                table: "SaleCancellations",
                column: "SaleId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "SaleAdvanceAdjustments");

            migrationBuilder.DropTable(
                name: "CustomerAdvanceTransactions");

            migrationBuilder.DropTable(
                name: "SaleCancellations");
        }
    }
}
