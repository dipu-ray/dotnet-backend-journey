using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class AddPurchaseReturnDueAdjustedAmount : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "DueAdjustedAmount",
                table: "PurchaseReturns",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DueAdjustedAmount",
                table: "PurchaseReturns");
        }
    }
}
