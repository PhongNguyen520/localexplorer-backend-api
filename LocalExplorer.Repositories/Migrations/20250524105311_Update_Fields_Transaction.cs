using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class Update_Fields_Transaction : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Method",
                table: "Transaction");

            migrationBuilder.RenameColumn(
                name: "Fee",
                table: "Transaction",
                newName: "Amount");

            migrationBuilder.AddColumn<string>(
                name: "AccountNumber",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "CheckoutUrl",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Currency",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "ExpiredAt",
                table: "Transaction",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<long>(
                name: "OrderCode",
                table: "Transaction",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "PaidAt",
                table: "Transaction",
                type: "datetimeoffset",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentLinkId",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "QRCode",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "ReturnCode",
                table: "Transaction",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "ReturnMessage",
                table: "Transaction",
                type: "nvarchar(max)",
                nullable: true);

			migrationBuilder.AddColumn<Guid>(
	        name: "BusinessId",
	        table: "Transaction",
	        type: "uniqueidentifier",
	        nullable: true);

			migrationBuilder.AddColumn<Guid>(
			name: "PricingPlanId",
			table: "Transaction",
			type: "uniqueidentifier",
			nullable: true);

		}

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
			migrationBuilder.DropColumn(
	            name: "BusinessId",
	            table: "Transaction");

			migrationBuilder.DropColumn(
				name: "PricingPlanId",
				table: "Transaction");

			migrationBuilder.DropColumn(
                name: "AccountNumber",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "CheckoutUrl",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "Currency",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "ExpiredAt",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "OrderCode",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "PaidAt",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "PaymentLinkId",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "QRCode",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "ReturnCode",
                table: "Transaction");

            migrationBuilder.DropColumn(
                name: "ReturnMessage",
                table: "Transaction");

            migrationBuilder.RenameColumn(
                name: "Amount",
                table: "Transaction",
                newName: "Fee");

            migrationBuilder.AddColumn<string>(
                name: "Method",
                table: "Transaction",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: false,
                defaultValue: "");

        }
    }
}
