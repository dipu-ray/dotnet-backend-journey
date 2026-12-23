using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class UpdateForeignKeyDeleteBehavior : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerCreditTransactions_Customers_CustomerId",
                table: "CustomerCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerCreditTransactions_SaleReturns_SaleReturnId",
                table: "CustomerCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseDetails_Products_ProductId",
                table: "PurchaseDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseDetails_Purchases_PurchaseId",
                table: "PurchaseDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchasePayments_Purchases_PurchaseId",
                table: "PurchasePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId",
                table: "PurchaseReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Suppliers_SupplierId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleDetails_Products_ProductId",
                table: "SaleDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalePayments_Sales_SaleId",
                table: "SalePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_Products_ProductId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_SaleDetails_SaleDetailId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_SaleReturns_SaleReturnId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturns_Sales_SaleId",
                table: "SaleReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Customers_CustomerId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierCreditTransactions_Purchases_PurchaseId",
                table: "SupplierCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierCreditTransactions_Suppliers_SupplierId",
                table: "SupplierCreditTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerCreditTransactions_Customers_CustomerId",
                table: "CustomerCreditTransactions",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerCreditTransactions_SaleReturns_SaleReturnId",
                table: "CustomerCreditTransactions",
                column: "SaleReturnId",
                principalTable: "SaleReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseDetails_Products_ProductId",
                table: "PurchaseDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseDetails_Purchases_PurchaseId",
                table: "PurchaseDetails",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchasePayments_Purchases_PurchaseId",
                table: "PurchasePayments",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId",
                table: "PurchaseReturnDetails",
                column: "PurchaseReturnId",
                principalTable: "PurchaseReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Suppliers_SupplierId",
                table: "Purchases",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleDetails_Products_ProductId",
                table: "SaleDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SalePayments_Sales_SaleId",
                table: "SalePayments",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_Products_ProductId",
                table: "SaleReturnDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_SaleDetails_SaleDetailId",
                table: "SaleReturnDetails",
                column: "SaleDetailId",
                principalTable: "SaleDetails",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_SaleReturns_SaleReturnId",
                table: "SaleReturnDetails",
                column: "SaleReturnId",
                principalTable: "SaleReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturns_Sales_SaleId",
                table: "SaleReturns",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Customers_CustomerId",
                table: "Sales",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierCreditTransactions_Purchases_PurchaseId",
                table: "SupplierCreditTransactions",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierCreditTransactions_Suppliers_SupplierId",
                table: "SupplierCreditTransactions",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerCreditTransactions_Customers_CustomerId",
                table: "CustomerCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_CustomerCreditTransactions_SaleReturns_SaleReturnId",
                table: "CustomerCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseDetails_Products_ProductId",
                table: "PurchaseDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseDetails_Purchases_PurchaseId",
                table: "PurchaseDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchasePayments_Purchases_PurchaseId",
                table: "PurchasePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId",
                table: "PurchaseReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_Purchases_Suppliers_SupplierId",
                table: "Purchases");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleDetails_Products_ProductId",
                table: "SaleDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SalePayments_Sales_SaleId",
                table: "SalePayments");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_Products_ProductId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_SaleDetails_SaleDetailId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturnDetails_SaleReturns_SaleReturnId",
                table: "SaleReturnDetails");

            migrationBuilder.DropForeignKey(
                name: "FK_SaleReturns_Sales_SaleId",
                table: "SaleReturns");

            migrationBuilder.DropForeignKey(
                name: "FK_Sales_Customers_CustomerId",
                table: "Sales");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierCreditTransactions_Purchases_PurchaseId",
                table: "SupplierCreditTransactions");

            migrationBuilder.DropForeignKey(
                name: "FK_SupplierCreditTransactions_Suppliers_SupplierId",
                table: "SupplierCreditTransactions");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerCreditTransactions_Customers_CustomerId",
                table: "CustomerCreditTransactions",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerCreditTransactions_SaleReturns_SaleReturnId",
                table: "CustomerCreditTransactions",
                column: "SaleReturnId",
                principalTable: "SaleReturns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseDetails_Products_ProductId",
                table: "PurchaseDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseDetails_Purchases_PurchaseId",
                table: "PurchaseDetails",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchasePayments_Purchases_PurchaseId",
                table: "PurchasePayments",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_PurchaseReturnDetails_PurchaseReturns_PurchaseReturnId",
                table: "PurchaseReturnDetails",
                column: "PurchaseReturnId",
                principalTable: "PurchaseReturns",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Purchases_Suppliers_SupplierId",
                table: "Purchases",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleDetails_Products_ProductId",
                table: "SaleDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SalePayments_Sales_SaleId",
                table: "SalePayments",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_Products_ProductId",
                table: "SaleReturnDetails",
                column: "ProductId",
                principalTable: "Products",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_SaleDetails_SaleDetailId",
                table: "SaleReturnDetails",
                column: "SaleDetailId",
                principalTable: "SaleDetails",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturnDetails_SaleReturns_SaleReturnId",
                table: "SaleReturnDetails",
                column: "SaleReturnId",
                principalTable: "SaleReturns",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SaleReturns_Sales_SaleId",
                table: "SaleReturns",
                column: "SaleId",
                principalTable: "Sales",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Sales_Customers_CustomerId",
                table: "Sales",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierCreditTransactions_Purchases_PurchaseId",
                table: "SupplierCreditTransactions",
                column: "PurchaseId",
                principalTable: "Purchases",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_SupplierCreditTransactions_Suppliers_SupplierId",
                table: "SupplierCreditTransactions",
                column: "SupplierId",
                principalTable: "Suppliers",
                principalColumn: "Id");
        }
    }
}
