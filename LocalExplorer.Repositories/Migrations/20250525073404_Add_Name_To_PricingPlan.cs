using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class Add_Name_To_PricingPlan : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Name",
                table: "PricingPlan",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Name",
                table: "PricingPlan");
           
        }
    }
}
