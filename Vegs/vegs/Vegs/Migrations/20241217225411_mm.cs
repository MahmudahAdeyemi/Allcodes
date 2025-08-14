using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Vegs.Migrations
{
    /// <inheritdoc />
    public partial class mm : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_wallets_Users_UserId",
                table: "wallets");

            migrationBuilder.DropIndex(
                name: "IX_wallets_UserId",
                table: "wallets");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "wallets",
                newName: "CustomerId");

            migrationBuilder.AddColumn<Guid>(
                name: "Wallet",
                table: "Customers",
                type: "char(36)",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                collation: "ascii_general_ci");

            migrationBuilder.CreateIndex(
                name: "IX_wallets_CustomerId",
                table: "wallets",
                column: "CustomerId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_wallets_Customers_CustomerId",
                table: "wallets",
                column: "CustomerId",
                principalTable: "Customers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_wallets_Customers_CustomerId",
                table: "wallets");

            migrationBuilder.DropIndex(
                name: "IX_wallets_CustomerId",
                table: "wallets");

            migrationBuilder.DropColumn(
                name: "Wallet",
                table: "Customers");

            migrationBuilder.RenameColumn(
                name: "CustomerId",
                table: "wallets",
                newName: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_wallets_UserId",
                table: "wallets",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_wallets_Users_UserId",
                table: "wallets",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
