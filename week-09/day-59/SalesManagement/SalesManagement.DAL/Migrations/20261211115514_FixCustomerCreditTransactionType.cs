
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SalesManagement.DAL.Migrations
{
    /// <inheritdoc />
    public partial class FixCustomerCreditTransactionType : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // SET OLD TRANSACTIONS AS CREDIT
            migrationBuilder.Sql(
                "UPDATE [CustomerCreditTransactions] " +
                "SET [TransactionType] = 1 " +
                "WHERE [TransactionType] = 0;"
            );

            // SET DEFAULT VALUE TO CREDIT
            migrationBuilder.AlterColumn<int>(
                name: "TransactionType",
                table: "CustomerCreditTransactions",
                type: "int",
                nullable: false,
                defaultValue: 1,
                oldClrType: typeof(int),
                oldType: "int");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<int>(
                name: "TransactionType",
                table: "CustomerCreditTransactions",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int",
                oldDefaultValue: 1);
        }
    }
}
