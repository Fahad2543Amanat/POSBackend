using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace PosBackendAPI.Migrations
{
    /// <inheritdoc />
    public partial class Ledgerwithacctype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "AccountType",
                table: "LedgerCustomerAccounts",
                type: "varchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "")
                .Annotation("MySql:CharSet", "utf8mb4");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "AccountType",
                table: "LedgerCustomerAccounts");
        }
    }
}
