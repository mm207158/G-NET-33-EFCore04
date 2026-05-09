using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace G_NET_33_EFCore04.Migrations
{
    /// <inheritdoc />
    public partial class test02 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAccounts_Customerss_CustomerId",
                table: "CustomerAccounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customerss",
                table: "Customerss");

            migrationBuilder.RenameTable(
                name: "Customerss",
                newName: "Customers");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customers",
                table: "Customers",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAccounts_Customers_CustomerId",
                table: "CustomerAccounts",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_CustomerAccounts_Customers_CustomerId",
                table: "CustomerAccounts");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Customers",
                table: "Customers");

            migrationBuilder.RenameTable(
                name: "Customers",
                newName: "Customerss");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Customerss",
                table: "Customerss",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_CustomerAccounts_Customerss_CustomerId",
                table: "CustomerAccounts",
                column: "CustomerId",
                principalTable: "Customerss",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
