using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class bigdata_servicetype : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767629/products/uploads/7530fffa-d1a4-4934-beac-ea2d4df9ff9c.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6794), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6794), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767628/products/uploads/bc5f092f-a2a9-4ab9-a691-1e429884238c.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768525/products/uploads/e4ae0a15-7429-4d18-9eb5-1cc6eb684648.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6900), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6900), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768524/products/uploads/f9d8f133-b61a-4f90-a14b-c50c07230a89.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767857/products/uploads/961aade8-d1a3-4100-b74b-5affa821a726.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6809), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6809), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767856/products/uploads/5409f7fc-c696-45d0-914f-2a93d751dd80.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768390/products/uploads/ee1d6f67-b546-4181-93d6-23fb9d93ccba.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6884), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6885), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768388/products/uploads/4f09df54-11a1-40bc-9213-f2c3ffdeead5.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768007/products/uploads/50611793-ffd4-4b80-9364-3c94e15bb12b.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6824), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6825), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768006/products/uploads/1c5dbd1e-e855-42f0-a071-9f1ef71eddb0.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768804/products/uploads/751d94de-455a-4c83-b169-49808896d83b.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6934), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6934), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768802/products/uploads/7009ab33-33d1-48ba-a12b-4caa122f4aa0.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767286/products/uploads/95463ecd-8b1a-4091-9663-8f49535fe819.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6776), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6777), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767282/products/uploads/82fff411-5fe7-4c05-b086-3e0ca15860ac.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768174/products/uploads/7069db68-a9a8-47ed-bfbf-bb8e50ab4985.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6868), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6868), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768173/products/uploads/90bc1798-e624-48aa-b992-d24e14e8430c.jpg" });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750769016/products/uploads/3d39aa24-9c98-426c-bc92-af9ea773e06b.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6950), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6951), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750769015/products/uploads/f18d3a72-7585-416d-9c9d-d7529eddf628.jpg" });

            
            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750766540/products/uploads/f94f233a-188e-469e-a9cc-c2d7ea6465bb.jpg", new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6569), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 695, DateTimeKind.Unspecified).AddTicks(6570), new TimeSpan(0, 7, 0, 0, 0)), "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750766526/products/uploads/c322eb04-219a-4630-8d73-81108f0efe0b.jpg" });

            migrationBuilder.InsertData(
                table: "BusinessService",
                columns: new[] { "Id", "BusinessId", "CreatedTime", "DeletedBy", "DeletedTime", "LastUpdatedBy", "LastUpdatedTime", "ServiceTypeId", "Status" },
                values: new object[,]
                {
                    { new Guid("11111111-0000-0000-0000-000000000001"), new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1023), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1023), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("11111111-0000-0000-0000-000000000002"), new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1026), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1027), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111123"), "Active" },
                    { new Guid("11111111-0000-0000-0000-000000000004"), new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1030), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1030), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("11111111-0000-0000-0000-000000000005"), new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1033), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1033), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111113"), "Active" },
                    { new Guid("11111111-0000-0000-0000-000000000006"), new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1038), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1038), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("11111111-0000-0000-0000-000000000007"), new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1041), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1041), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("a1b11111-1111-1111-1111-111111111111"), new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(990), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(991), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111113"), "Active" },
                    { new Guid("a1b11111-1111-1111-1111-111111111112"), new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(996), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(996), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("a1b11111-1111-1111-1111-111111111113"), new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(999), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1000), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111125"), "Active" },
                    { new Guid("a2b22222-2222-2222-2222-222222222211"), new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1003), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1003), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111113"), "Active" },
                    { new Guid("a2b22222-2222-2222-2222-222222222212"), new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1008), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1009), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111125"), "Active" },
                    { new Guid("a2b22222-2222-2222-2222-222222222213"), new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1012), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1012), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("e1e11111-1111-1111-1111-111111111112"), new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1015), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1016), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" },
                    { new Guid("e2e22222-1111-1111-1111-111111111111"), new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"), new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1019), new TimeSpan(0, 7, 0, 0, 0)), null, null, null, new DateTimeOffset(new DateTime(2025, 6, 24, 22, 9, 12, 696, DateTimeKind.Unspecified).AddTicks(1019), new TimeSpan(0, 7, 0, 0, 0)), new Guid("11111111-1111-1111-1111-111111111112"), "Active" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000001"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000002"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000004"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000005"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000006"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("11111111-0000-0000-0000-000000000007"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a1b11111-1111-1111-1111-111111111111"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a1b11111-1111-1111-1111-111111111112"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a1b11111-1111-1111-1111-111111111113"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a2b22222-2222-2222-2222-222222222211"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a2b22222-2222-2222-2222-222222222212"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("a2b22222-2222-2222-2222-222222222213"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("e1e11111-1111-1111-1111-111111111112"));

            migrationBuilder.DeleteData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("e2e22222-1111-1111-1111-111111111111"));

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3914), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3914), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4047), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4048), new TimeSpan(0, 7, 0, 0, 0)), null });

           
            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3933), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3933), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4025), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4026), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3953), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3954), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4095), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4096), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3887), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3887), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4003), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4003), new TimeSpan(0, 7, 0, 0, 0)), null });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4116), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4117), new TimeSpan(0, 7, 0, 0, 0)), null });

           
            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                columns: new[] { "Background", "CreatedTime", "LastUpdatedTime", "Logo" },
                values: new object[] { null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3647), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3647), new TimeSpan(0, 7, 0, 0, 0)), null });
        }
    }
}
