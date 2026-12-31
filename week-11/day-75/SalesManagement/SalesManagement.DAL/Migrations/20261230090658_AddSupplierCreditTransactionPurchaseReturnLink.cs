using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddSupplierCreditTransactionPurchaseReturnLink : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "PurchaseReturnId",
                table: "SupplierCreditTransactions",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupplierCreditTransactions_PurchaseReturnId",
                table: "SupplierCreditTransactions",
                column: "PurchaseReturnId");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierCreditTransactions_PurchaseReturns_PurchaseReturnId",
                table: "SupplierCreditTransactions",
                column: "PurchaseReturnId",
                principalTable: "PurchaseReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SupplierCreditTransactions_PurchaseReturns_PurchaseReturnId",
                table: "SupplierCreditTransactions");

            migrationBuilder.DropIndex(
                name: "IX_SupplierCreditTransactions_PurchaseReturnId",
                table: "SupplierCreditTransactions");

            migrationBuilder.DropColumn(
                name: "PurchaseReturnId",
                table: "SupplierCreditTransactions");
        }
    }
}
