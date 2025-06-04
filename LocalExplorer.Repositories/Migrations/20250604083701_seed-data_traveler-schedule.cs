using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class seeddata_travelerschedule : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Activity");

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Business",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7335), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7344), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7426), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7426), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7430), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7431), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7434), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7434), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7437), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7437), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7440), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7441), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7444), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 0, 910, DateTimeKind.Unspecified).AddTicks(7444), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
                columns: new[] { "Cost", "CreatedTime", "LastUpdatedTime" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(807), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(817), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
                columns: new[] { "Cost", "CreatedTime", "LastUpdatedTime" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1056), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1056), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("b8d6ece3-6439-4856-b018-5036b37edce2"),
                columns: new[] { "Cost", "CreatedTime", "LastUpdatedTime" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1071), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1071), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("3a0acf1d-4773-412d-a8bc-c5d63adc7366"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1236), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1236), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("46f90883-5b9a-44ae-83c6-d3f2a6ab2f05"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1232), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1232), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("67486413-c7a5-4769-94d3-0b490c4776b2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1240), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1240), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("d63c2985-a8d3-4e83-bae4-08a708ef512e"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1226), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1226), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1156), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1156), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1178), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1178), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1184), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1184), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1290), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1290), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1520), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1520), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1527), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1527), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1531), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1531), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1534), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1535), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1538), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 41, DateTimeKind.Unspecified).AddTicks(1539), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9136), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9136), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9145), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9145), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9156), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9157), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9160), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9160), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9171), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9171), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9184), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9184), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9187), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9188), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9190), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9191), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9193), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9194), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111121"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9201), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9201), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111122"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9204), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9204), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111123"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9207), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9208), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111124"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9211), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9211), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111125"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9214), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9214), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111126"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9217), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9218), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111127"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9221), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9221), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111128"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9224), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9225), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111129"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9230), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9230), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111130"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9233), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9234), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111131"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9237), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9237), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111132"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9240), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9240), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111133"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9243), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9244), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111134"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9246), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9247), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111135"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9250), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9251), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111136"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9253), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9254), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111137"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9258), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9259), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111138"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9261), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9262), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111139"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9264), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9265), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111140"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9267), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9268), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111141"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9270), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(9271), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "c44b0c06-5622-496a-842c-b5aa3635651f", "AQAAAAIAAYagAAAAEC8/ZxqTqzPFqfPVbtgdgPCZdZ2mYlDvSHktfGjwEjuSktX7lttZYjtcYA+tp+yK6g==", "3c019f60-43a6-4145-b578-0a63deac09c5" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "57b8ee20-bee5-426d-8b83-418395e2f9e7", "AQAAAAIAAYagAAAAEFH5IxQqHI4o0PfI2EH4tgsCIAJCTGVUKJaofEGSjStpIhFIyDpYhww2D/3OxMH7Ig==", "2883798d-4a24-4ad1-a257-de2454e51f6c" });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "Id", "AccessFailedCount", "Avatar", "ConcurrencyStamp", "CreatedTime", "DOB", "DeletedBy", "DeletedTime", "Email", "EmailConfirmed", "FirstName", "Gender", "LastName", "LastUpdatedBy", "LastUpdatedTime", "LockoutEnabled", "LockoutEnd", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "ScheduleCount", "SecurityStamp", "Status", "TwoFactorEnabled", "UserName" },
                values: new object[] { new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"), 0, null, "9d87a6c6-328e-4dad-a8df-c3d5c34df550", new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), new DateTime(2003, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), null, null, "traveler@gmail.com", true, "Vo", "Female", "Tam", null, new DateTimeOffset(new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 0, 0, 0, 0)), false, null, "TRAVELER@GMAIL.COM", "TRAVELER@GMAIL.COM", "AQAAAAIAAYagAAAAEBll6Uqkxrn0rgs9/HYSuyomMPdyjLdVvtn5IGZXBsYPUL9wgAWqOFvgshAdonW8qg==", "0988888888", true, 0, "dff11a69-26a1-4298-b85d-0fc0449a631b", "Active", false, "traveler@gmail.com" });

            migrationBuilder.InsertData(
                table: "Schedule",
                columns: new[] { "Id", "Accommodation", "Budget", "CreatedTime", "DeletedBy", "DeletedTime", "Description", "Destination", "EndDate", "LastUpdatedBy", "LastUpdatedTime", "MemberNumber", "Name", "StartDate", "Status", "UserId", "Vehicle" },
                values: new object[,]
                {
                    { new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Nhà nghỉ + Homestay", 8000000m, new DateTimeOffset(new DateTime(2025, 6, 4, 8, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7857), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Chuyến đi phượt 5 ngày đến các tỉnh vùng cao Tây Bắc.", "Hà Giang - Lào Cai - Yên Bái", new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7855), new TimeSpan(0, 7, 0, 0, 0)), 6, "Phượt Tây Bắc", new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"), "Ô tô" },
                    { new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"), "Khách sạn Tulip 3", 5000000m, new DateTimeOffset(new DateTime(2025, 6, 4, 8, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7821), new TimeSpan(0, 0, 0, 0, 0)), null, null, "Chuyến đi 3 ngày 2 đêm tại thành phố sương mù.", "Đà Lạt", new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7803), new TimeSpan(0, 7, 0, 0, 0)), 4, "Hành trình khám phá Đà Lạt", new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Active", new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"), "Xe máy" }
                });

            migrationBuilder.InsertData(
                table: "UserRoles",
                columns: new[] { "RoleId", "UserId" },
                values: new object[] { new Guid("11111111-1111-1111-1111-000000000002"), new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2") });

            migrationBuilder.InsertData(
                table: "Day",
                columns: new[] { "Id", "CreatedTime", "DateTime", "DayNumber", "DeletedBy", "DeletedTime", "LastUpdatedBy", "LastUpdatedTime", "Note", "ScheduleId", "Status", "Title" },
                values: new object[,]
                {
                    { new Guid("aaaa1111-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7932), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 7, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7932), new TimeSpan(0, 7, 0, 0, 0)), "Khởi hành từ Sài Gòn, đến Đà Lạt buổi chiều.", new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"), "Active", "Ngày 1 - Đến Đà Lạt" },
                    { new Guid("aaaa1111-0000-0000-0000-000000000002"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7941), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 7, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7941), new TimeSpan(0, 7, 0, 0, 0)), "Đi thung lũng Tình Yêu, Langbiang, Hồ Xuân Hương.", new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"), "Active", "Ngày 2 - Tham quan" },
                    { new Guid("aaaa1111-0000-0000-0000-000000000003"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7946), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 7, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7946), new TimeSpan(0, 7, 0, 0, 0)), "Trả phòng và về lại TP.HCM.", new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"), "Active", "Ngày 3 - Trở về" },
                    { new Guid("bbbb2222-0000-0000-0000-000000000001"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7950), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 9, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), 1, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7950), new TimeSpan(0, 7, 0, 0, 0)), "Di chuyển từ Hà Nội đến Hà Giang.", new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Active", "Ngày 1 - Xuất phát từ Hà Nội" },
                    { new Guid("bbbb2222-0000-0000-0000-000000000002"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7954), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 9, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), 2, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7955), new TimeSpan(0, 7, 0, 0, 0)), "Khám phá cao nguyên đá, phố cổ Đồng Văn.", new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Active", "Ngày 2 - Đồng Văn" },
                    { new Guid("bbbb2222-0000-0000-0000-000000000003"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7959), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 9, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), 3, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7959), new TimeSpan(0, 7, 0, 0, 0)), "Đèo Mã Pí Lèng, chợ phiên Mèo Vạc.", new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Active", "Ngày 3 - Mèo Vạc" },
                    { new Guid("bbbb2222-0000-0000-0000-000000000004"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7965), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 9, 4, 0, 0, 0, 0, DateTimeKind.Unspecified), 4, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7966), new TimeSpan(0, 7, 0, 0, 0)), "Di chuyển sang Sa Pa, nghỉ dưỡng.", new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Active", "Ngày 4 - Sa Pa" },
                    { new Guid("bbbb2222-0000-0000-0000-000000000005"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7970), new TimeSpan(0, 7, 0, 0, 0)), new DateTime(2025, 9, 5, 0, 0, 0, 0, DateTimeKind.Unspecified), 5, null, null, null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(7970), new TimeSpan(0, 7, 0, 0, 0)), "Kết thúc hành trình.", new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"), "Active", "Ngày 5 - Về lại Hà Nội" }
                });

            migrationBuilder.InsertData(
                table: "Activity",
                columns: new[] { "Id", "ActivityTypeId", "BusinessId", "CreatedTime", "DayId", "DeletedBy", "DeletedTime", "Description", "LastUpdatedBy", "LastUpdatedTime", "Note", "Status", "Timeline" },
                values: new object[,]
                {
                    { new Guid("1ca071c7-ba61-40eb-a5a5-fcf7ce4a3ec8"), new Guid("77777777-7777-7777-7777-777777777777"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8929), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000005"), null, null, "Dọn dẹp hành lý, kết thúc chuyén đi", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8929), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(11, 0, 0) },
                    { new Guid("2fc00e84-8389-4e0b-a692-2a3a64403021"), new Guid("55555555-5555-5555-5555-555555555555"), new Guid("b8d6ece3-6439-4856-b018-5036b37edce2"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8820), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000003"), null, null, "Đi mua quà lưu niệm", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8835), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(11, 0, 0) },
                    { new Guid("66b1fe23-8834-4496-a223-486bea383416"), new Guid("11111111-1111-1111-1111-111111111111"), new Guid("acea337f-a6f6-434d-b7fd-6faf3941c04b"), new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8157), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000002"), null, null, "Đi ăn sáng ở Nhà hàng chay An Lạc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8158), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(9, 0, 0) },
                    { new Guid("6ed054ca-c2ee-4b89-802f-017a2f468d19"), new Guid("77777777-7777-7777-7777-777777777777"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8713), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000002"), null, null, "Chụp ảnh ở làng hoa Vạn Thành", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8728), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(10, 0, 0) },
                    { new Guid("75cc3e02-24f2-4716-8224-6087fdcefead"), new Guid("44444444-4444-4444-4444-444444444444"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8861), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000001"), null, null, "Tham quan chợ phiên vùng cao", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8862), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(14, 0, 0) },
                    { new Guid("7df73f1c-daa9-43a6-b210-754964446255"), new Guid("77777777-7777-7777-7777-777777777777"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8881), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000003"), null, null, "Leo núi và ngắm cảnh Tây Bắc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8881), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(7, 0, 0) },
                    { new Guid("966e74f1-0507-48ec-84de-7071f9282de4"), new Guid("33333333-3333-3333-3333-333333333333"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8890), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000004"), null, null, "Ăn tối tại nhà hàng địa phương", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8890), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(19, 0, 0) },
                    { new Guid("adabfaed-3e90-482d-a4d6-1fa19824642a"), new Guid("44444444-4444-4444-4444-444444444444"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8876), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000002"), null, null, "Tham quan bản làng dân tộc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8877), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(15, 0, 0) },
                    { new Guid("b6d2ff0d-47d7-48b8-a231-d0aa48fe0b26"), new Guid("77777777-7777-7777-7777-777777777777"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8857), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000001"), null, null, "Khởi hành đi Tây Bắc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8858), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(8, 0, 0) },
                    { new Guid("bfa8e007-8cc8-4927-89b3-508c511cddc1"), new Guid("66666666-6666-6666-6666-666666666666"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8894), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000004"), null, null, "Nghỉ ngơi tại homestay Tây Bắc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8895), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(21, 0, 0) },
                    { new Guid("cad13ad6-d1f6-4efa-8106-418a7203beef"), new Guid("66666666-6666-6666-6666-666666666666"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8852), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000003"), null, null, "Nghỉ ngơi tại khach sạn và check out", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8853), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(14, 0, 0) },
                    { new Guid("d13c6af7-e398-48aa-b6cf-7675f325048f"), new Guid("77777777-7777-7777-7777-777777777777"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8132), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000001"), null, null, "Khởi hành, check in tại Khách sạn Tulip 3", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8132), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(5, 0, 0) },
                    { new Guid("e601e7f4-66db-4149-80bf-a007456b6d2d"), new Guid("44444444-4444-4444-4444-444444444444"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8885), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000003"), null, null, "Thưởng thức văn hóa cồng chiêng", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8886), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(10, 0, 0) },
                    { new Guid("ece31154-b334-42e2-b3aa-d7ccda0f5086"), new Guid("44444444-4444-4444-4444-444444444444"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8152), new TimeSpan(0, 7, 0, 0, 0)), new Guid("aaaa1111-0000-0000-0000-000000000001"), null, null, "Dạo quanh Đà Lạt: Thung lũng Tình yêu, Vườn Dâu, Cối Xay Gió", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8152), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(12, 0, 0) },
                    { new Guid("fb262bab-0354-4872-8644-6c08b3ddc063"), new Guid("22222222-2222-2222-2222-222222222222"), null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8872), new TimeSpan(0, 7, 0, 0, 0)), new Guid("bbbb2222-0000-0000-0000-000000000002"), null, null, "Ăn trưa với món đặc sản Tây Bắc", null, new DateTimeOffset(new DateTime(2025, 6, 4, 15, 37, 1, 105, DateTimeKind.Unspecified).AddTicks(8872), new TimeSpan(0, 7, 0, 0, 0)), null, "Active", new TimeOnly(11, 0, 0) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("1ca071c7-ba61-40eb-a5a5-fcf7ce4a3ec8"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("2fc00e84-8389-4e0b-a692-2a3a64403021"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("66b1fe23-8834-4496-a223-486bea383416"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("6ed054ca-c2ee-4b89-802f-017a2f468d19"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("75cc3e02-24f2-4716-8224-6087fdcefead"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("7df73f1c-daa9-43a6-b210-754964446255"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("966e74f1-0507-48ec-84de-7071f9282de4"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("adabfaed-3e90-482d-a4d6-1fa19824642a"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("b6d2ff0d-47d7-48b8-a231-d0aa48fe0b26"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("bfa8e007-8cc8-4927-89b3-508c511cddc1"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("cad13ad6-d1f6-4efa-8106-418a7203beef"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("d13c6af7-e398-48aa-b6cf-7675f325048f"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("e601e7f4-66db-4149-80bf-a007456b6d2d"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("ece31154-b334-42e2-b3aa-d7ccda0f5086"));

            migrationBuilder.DeleteData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("fb262bab-0354-4872-8644-6c08b3ddc063"));

            migrationBuilder.DeleteData(
                table: "UserRoles",
                keyColumns: new[] { "RoleId", "UserId" },
                keyValues: new object[] { new Guid("11111111-1111-1111-1111-000000000002"), new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2") });

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000003"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"));

            migrationBuilder.DeleteData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"));

            migrationBuilder.DeleteData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"));

            migrationBuilder.DropColumn(
                name: "Cost",
                table: "Business");

            migrationBuilder.AddColumn<decimal>(
                name: "Cost",
                table: "Activity",
                type: "decimal(18,2)",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4042), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4051), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4174), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4175), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4179), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4180), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4182), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4183), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4185), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4186), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4189), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4189), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4201), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 322, DateTimeKind.Unspecified).AddTicks(4201), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(1787), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(1797), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2001), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2001), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("b8d6ece3-6439-4856-b018-5036b37edce2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2016), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2016), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("3a0acf1d-4773-412d-a8bc-c5d63adc7366"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2168), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2168), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("46f90883-5b9a-44ae-83c6-d3f2a6ab2f05"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2164), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2165), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("67486413-c7a5-4769-94d3-0b490c4776b2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2171), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2172), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("d63c2985-a8d3-4e83-bae4-08a708ef512e"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2159), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2159), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2100), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2100), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2112), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2113), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2118), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2119), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2218), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2219), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2436), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2436), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2441), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2442), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2445), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2446), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2449), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2450), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2453), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2454), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2929), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2932), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2946), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2946), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2950), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2951), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2955), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2956), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2959), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2960), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2964), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2964), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2976), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2977), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2981), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2982), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2985), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2986), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111121"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2991), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2991), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111122"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2996), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(2997), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111123"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3001), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3002), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111124"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3006), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3006), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111125"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3010), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3010), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111126"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3017), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3017), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111127"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3021), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3021), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111128"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3024), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3025), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111129"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3028), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3028), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111130"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3032), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3032), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111131"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3036), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3036), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111132"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3040), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3041), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111133"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3044), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3045), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111134"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3052), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3052), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111135"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3056), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3057), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111136"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3060), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3060), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111137"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3066), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3066), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111138"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3069), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3070), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111139"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3072), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3073), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111140"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3076), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3077), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111141"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3080), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 5, 29, 19, 43, 22, 446, DateTimeKind.Unspecified).AddTicks(3081), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5fa94ac9-4db6-49ff-96f7-9f210a4c4cee", "AQAAAAIAAYagAAAAEC34lLHg6lAp0iPI+ewN9EX/qm+wWiaIBerAnynTVcFpy7LBRS1XsCQGkBiehFrgvA==", "fe43e08a-b26f-4ea9-87be-c1e8645cd9c6" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "7216af06-fb81-4296-b939-5b3ad2c473a5", "AQAAAAIAAYagAAAAEFWOqX8F5TuiA/OPhJJOr+KfE+mKHNGvv995QNBZAL1nmbz2iEFvbwD8dDaAolWP0Q==", "da83a703-8caf-4b42-bd16-25b7ae486810" });
        }
    }
}
