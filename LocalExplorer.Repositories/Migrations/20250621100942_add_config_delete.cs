using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class add_config_delete : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookmark_Business_BusinessId",
                table: "Bookmark");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookmark_Collection_CollectionId",
                table: "Bookmark");

            migrationBuilder.DropForeignKey(
                name: "FK_Collection_User_UserId",
                table: "Collection");

            

            migrationBuilder.AddForeignKey(
                name: "FK_Bookmark_Business_BusinessId",
                table: "Bookmark",
                column: "BusinessId",
                principalTable: "Business",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookmark_Collection_CollectionId",
                table: "Bookmark",
                column: "CollectionId",
                principalTable: "Collection",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Collection_User_UserId",
                table: "Collection",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Bookmark_Business_BusinessId",
                table: "Bookmark");

            migrationBuilder.DropForeignKey(
                name: "FK_Bookmark_Collection_CollectionId",
                table: "Bookmark");

            migrationBuilder.DropForeignKey(
                name: "FK_Collection_User_UserId",
                table: "Collection");

            

            migrationBuilder.AddForeignKey(
                name: "FK_Bookmark_Business_BusinessId",
                table: "Bookmark",
                column: "BusinessId",
                principalTable: "Business",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Bookmark_Collection_CollectionId",
                table: "Bookmark",
                column: "CollectionId",
                principalTable: "Collection",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Collection_User_UserId",
                table: "Collection",
                column: "UserId",
                principalTable: "User",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
