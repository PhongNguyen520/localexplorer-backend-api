using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace LocalExplorer.Repositories.Migrations
{
    /// <inheritdoc />
    public partial class bigdata : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("1ca071c7-ba61-40eb-a5a5-fcf7ce4a3ec8"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3285), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3286), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("2fc00e84-8389-4e0b-a692-2a3a64403021"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3209), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3213), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("66b1fe23-8834-4496-a223-486bea383416"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3160), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3160), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("6ed054ca-c2ee-4b89-802f-017a2f468d19"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3185), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3191), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("75cc3e02-24f2-4716-8224-6087fdcefead"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3240), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3240), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("7df73f1c-daa9-43a6-b210-754964446255"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3258), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3258), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("966e74f1-0507-48ec-84de-7071f9282de4"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3273), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3273), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("adabfaed-3e90-482d-a4d6-1fa19824642a"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3252), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3252), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("b6d2ff0d-47d7-48b8-a231-d0aa48fe0b26"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3234), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3235), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("bfa8e007-8cc8-4927-89b3-508c511cddc1"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3280), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3280), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("cad13ad6-d1f6-4efa-8106-418a7203beef"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3227), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3227), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("d13c6af7-e398-48aa-b6cf-7675f325048f"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3129), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3130), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("e601e7f4-66db-4149-80bf-a007456b6d2d"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3264), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3265), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("ece31154-b334-42e2-b3aa-d7ccda0f5086"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3153), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3153), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("fb262bab-0354-4872-8644-6c08b3ddc063"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3245), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3246), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 908, DateTimeKind.Unspecified).AddTicks(9916), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 908, DateTimeKind.Unspecified).AddTicks(9928), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(11), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(11), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(15), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(15), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(18), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(19), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(21), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(21), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(31), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(32), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(34), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 52, 909, DateTimeKind.Unspecified).AddTicks(34), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8491), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8502), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8701), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8702), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("b8d6ece3-6439-4856-b018-5036b37edce2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8739), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8739), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.InsertData(
                table: "Business",
                columns: new[] { "Id", "AvgRating", "Background", "CloseTime", "Cost", "CreatedTime", "DeletedBy", "DeletedTime", "Description", "ExpiredTime", "FavoriteCount", "Hightlight", "Introduction", "LastUpdatedBy", "LastUpdatedTime", "Logo", "Name", "OpenTime", "PricingPlanId", "Status", "TotalFeedback", "UserId", "Website" },
                values: new object[,]
                {
                    { new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"), 0m, null, new TimeSpan(0, 22, 0, 0, 0), 150000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3914), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Quán có không gian vừa phải, trang trí đơn giản và bình dân. Tuy nhiên, khá ấm cúng và sạch sẽ. Khách đến đây ăn rất đông, cả khách địa phương và khách du lịch.\r\n\r\n \r\n\r\nChất lượng chính là điều làm nên tên tuổi của Lẩu gà lá é 668, với nguồn nguyên liệu được chọn lọc kĩ lưỡng từ trang trại và các nhà cung cấp uy tín. Điểm nổi bật của lẩu gà lá é 668 là sự tinh tế trong việc lựa chọn gà quê. Những con gà tươi ngon, thịt dai và ngọt đi cùng nước dùng đậm đà hòa quyện với hương thơm của lá é tạo nên một trải nghiệm ẩm thực độc đáo, khó quên.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Lẩu gà lá é đặc sản.@trimposition@Phục vụ nhanh, không phải đợi.@trimposition@Không gian rộng, thoáng.", "Quán lẩu gà lá é nổi tiếng, chuẩn vị Đà Lạt, không gian rộng rãi thoáng mát.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3914), new TimeSpan(0, 7, 0, 0, 0)), null, "Lẩu Gà Lá É 668", new TimeSpan(0, 10, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/KIMHOANG.TR/" },
                    { new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"), 0m, null, new TimeSpan(0, 21, 0, 0, 0), 70000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4047), new TimeSpan(0, 7, 0, 0, 0)), null, null, "The Wilder Nest là một địa chỉ kết hợp homestay và quán cà phê, cách trung tâm thành phố Đà Lạt khoảng 7km nhưng lại mang một không khí hoàn toàn khác. Tránh xa cái tấp nập, chật chội của một thành phố du lịch, nơi đây là chốn bình yên, tĩnh lặng với những sắc màu thật đời thường, gần gũi. Nằm ở khu vực đèo Prenn, The Wilder-nest mang đến cảm giác tách biệt với thế giới. Cà phê pha máy chuẩn gu, không gian mở, âm nhạc nhẹ nhàng. Thích hợp đọc sách, hẹn hò hay thư giãn.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "View đồi núi cực chill.@trimposition@Cafe chất lượng, rang xay tại chỗ.@trimposition@Không gian cực kỳ yên tĩnh.", "Quán café chill giữa rừng thông, nổi tiếng với view núi đồi và sự yên bình.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4048), new TimeSpan(0, 7, 0, 0, 0)), null, "The Wilder-nest Café", new TimeSpan(0, 7, 30, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/thewildernest.dl/" },
                    { new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"), 0m, null, new TimeSpan(0, 21, 0, 0, 0), 35000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3933), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Cối Xay Gió không chỉ là tiệm bánh mì mà còn là một phần văn hóa Đà Lạt. Bánh mì nóng giòn, pate béo ngậy, cùng nhiều loại bánh ngọt được yêu thích. Bức tường vàng là điểm sống ảo nổi tiếng không thể bỏ qua. Tiệm có rất nhiều loại bánh mì với nhân ngọt và nhân mặn để bạn lựa chọn. Trong đó, bánh nhân mặn được nhiều thực khách yêu thích như: Nhân mỳ gà cay, nhân trứng ốp la, gà tỏi… Bánh ngọt thì có nhân phô mai chà bông, mứt dâu, milo… Với sự đa dạng này, chắc chắn sẽ làm hài lòng bất cứ ai ghé qua.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Tường vàng check-in huyền thoại.@trimposition@Bánh mì nóng, ngon đúng vị.@trimposition@Thức uống ăn kèm đa dạng.", "Tiệm bánh với bức tường vàng nổi tiếng – biểu tượng check-in của Đà Lạt.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3933), new TimeSpan(0, 7, 0, 0, 0)), null, "Tiệm Bánh Cối Xay Gió", new TimeSpan(0, 7, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/cxg.vn/" },
                    { new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"), 0m, null, new TimeSpan(0, 22, 0, 0, 0), 150000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4025), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Bạn đã bao giờ thưởng thức các món ăn Hàn Quốc nhưng giá lại ‘rẻ như món Việt’ chưa? Fungi Chingu Đà Lạt là hệ thống nhà hàng như vậy đấy, nằm tại 01 Nguyễn Thị Minh Khai (ngay chợ Đà Lạt, tầng trệt khách sạn Nice Dream - Hải Sơn cũ). Quán có không gian khá rộng, thoải mái. Đồ ăn ngon, nhân viên lại chu đáo, nhiệt tình nên Fungi Chingu chiếm được rất nhiều cảm tình của khách địa phương cũng như du khách trong và ngoài nước.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Món Hàn chuẩn vị.@trimposition@Không gian ấm cúng, trẻ trung.@trimposition@Phục vụ chuyên nghiệp.", "Quán nướng phong cách Hàn Quốc, nổi tiếng tại Đà Lạt với đồ ăn chất lượng và giá hợp lý.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4026), new TimeSpan(0, 7, 0, 0, 0)), null, "Fungi Chingu - Quán Nướng Hàn Quốc", new TimeSpan(0, 11, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://dalat.vn/vi/fungichingu" },
                    { new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"), 0m, null, new TimeSpan(0, 22, 0, 0, 0), 200000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3953), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Song May mang đến trải nghiệm ẩm thực đẳng cấp giữa thiên nhiên. Thực đơn phong phú từ các món dân dã đến đặc sản núi rừng. Không gian mở phù hợp tiệc tùng, họp mặt gia đình, doanh nghiệp. Tại Nhà hàng SongMay Đà Lạt, chúng tôi không chỉ là nơi để quý khách thưởng thức những món ăn ngon, mà còn là điểm đến lý tưởng để tham quan, ngắm cảnh và nghỉ ngơi sau những hoạt động sôi động tại Festival Hoa. Với không gian ấm cúng và dịch vụ chuyên nghiệp, chúng tôi cam kết tạo ra một trải nghiệm ẩm thực và du lịch đáng nhớ cho quý khách. Đặc biệt, để gửi lời tri ân đến quý khách hàng, chúng tôi có chương trình ưu đãi đặc biệt: Mỗi thực khách khi đến Nhà hàng SongMay Đà Lạt sẽ được tặng ngay món Best Seller của Nhà Hàng là một phần cà tím cuộn thịt chiên xù thơm ngon và hấp dẫn. Hãy đến và thưởng thức món ăn đặc biệt này cùng với chúng tôi để trải nghiệm hương vị tinh tế và độc đáo của Đà Lạt!", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Ẩm thực Việt tinh tế.@trimposition@Không gian sân vườn đồi thông.@trimposition@Phục vụ chuyên nghiệp.", "Nhà hàng sân vườn cao cấp, chuyên món ăn Việt, view đồi thông thoáng đãng.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3954), new TimeSpan(0, 7, 0, 0, 0)), null, "Nhà Hàng Song May", new TimeSpan(0, 9, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/SongMayDaLat/" },
                    { new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"), 0m, null, new TimeSpan(0, 23, 0, 0, 0), 150000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4095), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Quán đẹp, không gian sang trọng, có lầu 2 ngồi trệt. Ngồi trên cao ăn món nhật và nhìn xuống bên dưới rất tuyệt vời. Đi ăn cùng gia đình bạn bè người yêu là rất hợp lý. Món ăn ngon, phục vụ chu đáo tận tình. Ăn sashimi cá bạch tuộc rất tôt cho sức khoẻ. Món Lẩu cá thác lác, cá bớp rất tươi, và món nướng ướp ngon. Quán phục vụ cả lẩu và nướng, sashimi cá bạch tuộc tốt cho sức khỏe. Lẩu cá thác lác, cá bớp tươi; thịt nướng ướp đậm đà. Không gian thích hợp cho gia đình, bạn bè, người yêu.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Không gian sang trọng@trimposition@Phục vụ tận tình@trimposition@Món Nhật – lẩu & nướng đa dạng", "Quán đẹp, không gian sang trọng, có lầu 2; món Nhật & lẩu nướng ngon, phục vụ chu đáo.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4096), new TimeSpan(0, 7, 0, 0, 0)), null, "Sushi Tokyo – Nướng & Lẩu", new TimeSpan(0, 10, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), null },
                    { new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"), 0m, null, new TimeSpan(0, 21, 30, 0, 0), 60000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3887), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Túi Mơ To mang phong cách bohemian nhẹ nhàng, nằm lọt thỏm giữa đồi thông. Không gian mộc mạc, âm nhạc du dương, thích hợp để chill buổi sáng hoặc ngắm hoàng hôn. Thức uống chất lượng với cà phê arabica đặc sản vùng cao nguyên. Tiệm là giấc mơ của team Reply1994 là có một quán nhỏ nhỏ xinh xinh để mời bạn bè tới chơi, ngắm nhìn thung lũng.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Không gian boho giữa rừng thông.@trimposition@Góc sống ảo đẹp mê ly.@trimposition@Menu nước uống đặc sắc.", "Một tiệm cà phê thơ mộng giữa rừng hoa, góc sống ảo lãng mạn và yên tĩnh.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3887), new TimeSpan(0, 7, 0, 0, 0)), null, "Tiệm Cà Phê Túi Mơ To", new TimeSpan(0, 6, 30, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/tiemcaphe.tuimoto/" },
                    { new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"), 0m, null, new TimeSpan(0, 23, 30, 0, 0), 100000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4003), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Chợ Đêm Đà Lạt là địa điểm không thể bỏ qua khi đến phố núi. Từ các món ăn đường phố hấp dẫn như bánh tráng nướng, sữa đậu nành nóng, xiên nướng… đến quần áo, đặc sản, quà lưu niệm, tất cả đều có ở đây. Chợ đêm Đà Lạt còn được biết đến với cái tên thú vị \"Chợ Âm Phủ\". Đây là điểm đến nổi tiếng, thu hút du khách khi ghé thăm thành phố ngàn hoa. Điều đặc biệt và gây tò mò cho du khách chính là tên gọi có phần ma mị của khu chợ Đà Lạt này. \r\n\r\nSở dĩ có tên gọi này là bởi ngày đầu mới thành lập, nơi đây chuyên bán đồ ăn đêm với rải rác vài quán hàng rong. Khi màn đêm buông xuống, giữa màn sương lạnh của cao nguyên, vài ngọn đèn dầu le lói bập bùng mang đến cảm giác mờ mờ ảo ảo. Do đó, nhiều người đã gọi khu chợ này là “Chợ Âm Phủ”.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Thiên đường ẩm thực về đêm.@trimposition@Mua đặc sản làm quà.@trimposition@Không khí náo nhiệt, vui vẻ.", "Khu chợ nhộn nhịp, tập trung đầy đủ món ngon, đặc sản và đồ lưu niệm.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4003), new TimeSpan(0, 7, 0, 0, 0)), null, "Chợ Đêm Đà Lạt", new TimeSpan(0, 17, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.vietnamairlines.com/nz/vi/useful-information/travel-guide/cho-dem-da-lat" },
                    { new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"), 0m, null, new TimeSpan(0, 20, 0, 0, 0), 40000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4116), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Quán bánh căn Nhà Chung vốn là một trong những địa điểm được người người nhà nhà đến Đà Lạt là nhất định phải ghé qua. Bánh Căn Nhà Chung được người địa phương lẫn du khách ưa chuộng nhờ bánh căn nóng giòn, trứng gà/vịt béo ngậy ăn cùng mỡ hành và nước chấm xíu mại đặc trưng. Không gian giản dị, mộc mạc, giá bình dân.", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "Bánh căn trứng, xíu mại ngon khó cưỡng.@trimposition@Phục vụ nhanh, giá rẻ.@trimposition@Gần trung tâm, dễ tìm.", "Tiệm bánh căn truyền thống, nổi tiếng với topping đa dạng và nước chấm đặc biệt.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4117), new TimeSpan(0, 7, 0, 0, 0)), null, "Bánh Căn Nhà Chung", new TimeSpan(0, 6, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://www.facebook.com/locduong01012000/" },
                    { new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"), 0m, null, new TimeSpan(0, 22, 0, 0, 0), 50000m, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3647), new TimeSpan(0, 7, 0, 0, 0)), null, null, "Đà Lạt nơi tôi sinh ra và lớn lên vừa đủ an nhiên để cho tôi một khoảng lặng sau những năm tháng bon chen tại thành phố Sài Gòn hoa lệ. Những năm tháng được sống trọn vẹn với tình yêu và đam mê của chính mình, được đi khắp bốn phương, được tiếp cận và học hỏi từ nhiều nền văn hoá… Nghề Hướng dẫn viên du lịch đã tạo cho tôi cảm hứng để quay lại Đà Lạt. Đó như “Ngày trở về” để làm điều gì đó thay lời cảm ơn với mảnh đất nơi này, cảm xúc và kỷ niệm nơi đây suốt năm tháng tôi lớn lên vẫn còn đó… vẫn phủ đầy sương vào sớm mai, vẫn lập đông sau mỗi độ thu về, vẫn những con đường dốc quanh co, vẫn những hàng thông rì rào như muốn nói điều gì đó, vẫn chạnh lòng một chút gì đó cô đơn giữa phố đông người, vẫn yêu Đà Lạt tha thiết từ tận trái tim mình. Đà Lạt View được dần hình thành với những cảm xúc như thế…", new DateTimeOffset(new DateTime(2030, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), new TimeSpan(0, 7, 0, 0, 0)), 0, "View đồi núi, sống ảo cực đẹp.@trimposition@Cà phê rang xay nguyên chất, đậm vị Việt.@trimposition@Không gian decor vintage, ấm cúng như ở nhà.", "Đà Lạt View là địa điểm check-in phong cách Nhật, coffee, nhà hàng và cho thuê đồ Kimono_Yukata. Không gian tại Đà Lạt View được chia thành nhiều sảnh khác nhau, mỗi không gian có một đặc trưng riêng biệt.", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3647), new TimeSpan(0, 7, 0, 0, 0)), null, "Đà Lạt View Coffee", new TimeSpan(0, 6, 0, 0, 0), new Guid("22222222-6666-6666-6666-666666666666"), "Active", 0, new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"), "https://dalatview.vn" }
                });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("3a0acf1d-4773-412d-a8bc-c5d63adc7366"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8881), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8882), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("46f90883-5b9a-44ae-83c6-d3f2a6ab2f05"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8878), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8878), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("67486413-c7a5-4769-94d3-0b490c4776b2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8884), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8885), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("d63c2985-a8d3-4e83-bae4-08a708ef512e"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8872), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8873), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2959), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2960), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3001), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3002), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3007), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3008), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3012), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3013), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3021), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3021), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3026), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3026), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3031), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3031), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3037), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3037), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8817), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8818), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8828), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8829), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8834), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8834), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8923), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(8924), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9107), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9108), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9112), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9112), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9115), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9116), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9120), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9121), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9124), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 24, DateTimeKind.Unspecified).AddTicks(9124), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 10, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2860), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2858), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 10, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2796), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(2780), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3388), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3389), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3397), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3398), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3408), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3408), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3412), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3412), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3438), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3439), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3453), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3453), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3457), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3458), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3461), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3462), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3466), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3466), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111121"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3470), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3471), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111122"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3474), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3475), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111123"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3478), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3479), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111124"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3482), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3482), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111125"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3499), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3500), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111126"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3503), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3504), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111127"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3507), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3508), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111128"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3512), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3512), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111129"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3516), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3516), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111130"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3520), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3520), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111131"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3524), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3524), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111132"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3527), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3528), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111133"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3533), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3534), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111134"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3537), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3538), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111135"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3541), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3542), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111136"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3545), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3546), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111137"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3549), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3550), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111138"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3554), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3554), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111139"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3558), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3558), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111140"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3562), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3562), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111141"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3567), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(3568), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "5c377d40-366b-4a6a-9405-d1bf54424518", "AQAAAAIAAYagAAAAEJ5vdc98oCT5ZoO6+GknVF7rUGCblGxBUnwrA1uate5bD1YTkgzsbynm582Gk33EHg==", "93d859fe-03b1-44bb-8caa-27bc09c5a2e2" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "710f5c23-80dd-405c-9b82-f262f66edb24", "AQAAAAIAAYagAAAAEAdwkUSZFG1SMgkY8yI4sWPHCYzLp2AS1g1p4IRajXgfvfPD8ZZ/tXHnbqqMtqlZYw==", "39647e5c-73d3-4227-8454-94a03cf4ff2f" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "6a6128c8-6784-4962-8606-f594cd08ba8e", "AQAAAAIAAYagAAAAEL+2sL84NFy4bHkGCciPS1AMtbO49QpFyRCALWzufwFoyey8k83GmspOYk4H+7BuUA==", "768bce87-b81a-4c58-8ab7-287f0a31d6fc" });

            migrationBuilder.InsertData(
                table: "Location",
                columns: new[] { "Id", "AddressDetail", "BusinessId", "CountryCode", "CountryName", "CreatedTime", "DeletedBy", "DeletedTime", "DistrictCode", "DistrictName", "LastUpdatedBy", "LastUpdatedTime", "Latitude", "Longitude", "ProvinceCode", "ProvinceName", "Status", "WardCode", "WardName" },
                values: new object[,]
                {
                    { new Guid("6db7aa5d-90f3-4471-911c-e3d944bdd0e9"), "Kim Cương, khu Chợ Đà Lạt", new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4364), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4364), new TimeSpan(0, 7, 0, 0, 0)), 11.94221m, 108.44159m, "68", "Lâm Đồng", "Active", "26735", "Phường 1" },
                    { new Guid("74674d08-0098-4a36-aa94-6c313bc2590e"), "Đèo Prenn, Lâm Đồng", new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4379), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4380), new TimeSpan(0, 7, 0, 0, 0)), 11.93112m, 108.43834m, "68", "Lâm Đồng", "Active", "26737", "Phường 10" },
                    { new Guid("8a394248-ed29-4f20-9b55-e37cdd3cdf5a"), "277–279 Phan Đình Phùng", new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4393), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4394), new TimeSpan(0, 7, 0, 0, 0)), 11.942m, 108.443m, "68", "Lâm Đồng", "Active", "26732", "Phường 2" },
                    { new Guid("addf4520-1bb1-4050-9fee-5ad4303cef00"), "45 Nguyễn Du", new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4385), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4386), new TimeSpan(0, 7, 0, 0, 0)), 11.943m, 108.441m, "68", "Lâm Đồng", "Active", "26735", "Phường 1" },
                    { new Guid("dc386c1c-23e6-4e07-8f3a-2cb9aad5e171"), "99 Nguyễn Văn Cừ", new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4347), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4348), new TimeSpan(0, 7, 0, 0, 0)), 11.94699m, 108.44112m, "68", "Lâm Đồng", "Active", "26735", "Phường 1" },
                    { new Guid("dcf37d29-7eda-4d18-963b-cc447f6f6e9d"), "25 Hoàng Hoa Thám", new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4354), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4355), new TimeSpan(0, 7, 0, 0, 0)), 11.94012m, 108.45258m, "68", "Lâm Đồng", "Active", "26737", "Phường 10" },
                    { new Guid("e78f3f2a-2cc3-4186-98aa-641fc60c08af"), "33 Hai Bà Trưng", new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4372), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4373), new TimeSpan(0, 7, 0, 0, 0)), 11.94567m, 108.44377m, "68", "Lâm Đồng", "Active", "26739", "Phường 4" },
                    { new Guid("f628ab49-e4b4-4a69-b361-db79510ed3ca"), "45 Đặng Thái Thân", new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4331), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4332), new TimeSpan(0, 7, 0, 0, 0)), 11.94512m, 108.45789m, "68", "Lâm Đồng", "Active", "26736", "Phường 3" },
                    { new Guid("f9697988-cbf8-4cdd-a20f-1991f1321d70"), "49 Khe Sanh, Phường 10", new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4315), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4316), new TimeSpan(0, 7, 0, 0, 0)), 11.94276m, 108.44035m, "68", "Lâm Đồng", "Active", "26735", "Phường 1" },
                    { new Guid("fb0099b3-9e02-487e-88af-5199604b9750"), "2B Chu Văn An", new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"), "VN", "Việt Nam", new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4339), new TimeSpan(0, 7, 0, 0, 0)), null, null, "661", "Thành phố Đà Lạt", null, new DateTimeOffset(new DateTime(2025, 6, 24, 17, 43, 53, 85, DateTimeKind.Unspecified).AddTicks(4340), new TimeSpan(0, 7, 0, 0, 0)), 11.94276m, 108.44035m, "68", "Lâm Đồng", "Active", "26703", "Phường 3" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("6db7aa5d-90f3-4471-911c-e3d944bdd0e9"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("74674d08-0098-4a36-aa94-6c313bc2590e"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("8a394248-ed29-4f20-9b55-e37cdd3cdf5a"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("addf4520-1bb1-4050-9fee-5ad4303cef00"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("dc386c1c-23e6-4e07-8f3a-2cb9aad5e171"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("dcf37d29-7eda-4d18-963b-cc447f6f6e9d"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("e78f3f2a-2cc3-4186-98aa-641fc60c08af"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("f628ab49-e4b4-4a69-b361-db79510ed3ca"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("f9697988-cbf8-4cdd-a20f-1991f1321d70"));

            migrationBuilder.DeleteData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("fb0099b3-9e02-487e-88af-5199604b9750"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("19e7323d-b16e-4a94-8f85-ef02d17862de"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4d95c9de-3f6a-4303-b24c-63c26113eb4b"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("70fa81fd-33b4-46f7-8938-9c41592917b2"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("89c5e57c-621a-4de4-a75d-f72e2361c9f2"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"));

            migrationBuilder.DeleteData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("c5404aad-65ea-45cd-8a48-3c9021f006c9"));

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("1ca071c7-ba61-40eb-a5a5-fcf7ce4a3ec8"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5474), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5474), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("2fc00e84-8389-4e0b-a692-2a3a64403021"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5409), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5413), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("66b1fe23-8834-4496-a223-486bea383416"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5364), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5364), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("6ed054ca-c2ee-4b89-802f-017a2f468d19"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5388), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5394), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("75cc3e02-24f2-4716-8224-6087fdcefead"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5441), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5441), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("7df73f1c-daa9-43a6-b210-754964446255"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5455), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5455), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("966e74f1-0507-48ec-84de-7071f9282de4"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5465), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5465), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("adabfaed-3e90-482d-a4d6-1fa19824642a"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5450), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5450), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("b6d2ff0d-47d7-48b8-a231-d0aa48fe0b26"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5436), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5437), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("bfa8e007-8cc8-4927-89b3-508c511cddc1"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5470), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5470), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("cad13ad6-d1f6-4efa-8106-418a7203beef"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5431), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5431), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("d13c6af7-e398-48aa-b6cf-7675f325048f"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5309), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5309), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("e601e7f4-66db-4149-80bf-a007456b6d2d"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5461), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5461), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("ece31154-b334-42e2-b3aa-d7ccda0f5086"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5358), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5359), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Activity",
                keyColumn: "Id",
                keyValue: new Guid("fb262bab-0354-4872-8644-6c08b3ddc063"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5445), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5445), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2406), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2415), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2510), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2511), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("33333333-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2515), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2515), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("44444444-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2518), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2519), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("55555555-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2521), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2522), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("66666666-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2525), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2525), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ActivityTypes",
                keyColumn: "Id",
                keyValue: new Guid("77777777-7777-7777-7777-777777777777"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2528), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 666, DateTimeKind.Unspecified).AddTicks(2528), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8470), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8480), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8622), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8622), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Business",
                keyColumn: "Id",
                keyValue: new Guid("b8d6ece3-6439-4856-b018-5036b37edce2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8655), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8655), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("3a0acf1d-4773-412d-a8bc-c5d63adc7366"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8780), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8780), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("46f90883-5b9a-44ae-83c6-d3f2a6ab2f05"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8776), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8777), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("67486413-c7a5-4769-94d3-0b490c4776b2"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8786), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8786), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "BusinessService",
                keyColumn: "Id",
                keyValue: new Guid("d63c2985-a8d3-4e83-bae4-08a708ef512e"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8770), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8771), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5186), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5186), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5205), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5206), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("aaaa1111-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5210), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5210), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000001"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5222), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5222), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000002"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5226), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5227), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000003"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5231), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5231), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000004"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5235), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5236), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Day",
                keyColumn: "Id",
                keyValue: new Guid("bbbb2222-0000-0000-0000-000000000005"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5240), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5241), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8715), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8715), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8727), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8727), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Location",
                keyColumn: "Id",
                keyValue: new Guid("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8732), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8733), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-1111-1111-1111-111111111111"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8824), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8825), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8969), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8969), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-3333-3333-3333-333333333333"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8974), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8974), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-4444-4444-4444-444444444444"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8978), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8978), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-5555-5555-5555-555555555555"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8981), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8982), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "PricingPlan",
                keyColumn: "Id",
                keyValue: new Guid("22222222-6666-6666-6666-666666666666"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8985), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 781, DateTimeKind.Unspecified).AddTicks(8985), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("100c6276-88ab-4e6a-8363-04993ad78a08"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 10, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5123), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5121), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "Schedule",
                keyColumn: "Id",
                keyValue: new Guid("48d2873b-d9ec-4f7f-af56-a62d89400c0d"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 10, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5081), new TimeSpan(0, 0, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5066), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111112"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5552), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5553), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111113"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5557), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5558), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111114"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5565), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5565), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111115"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5568), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5568), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111116"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5585), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5586), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111117"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5589), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5589), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111118"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5592), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5592), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111119"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5595), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5595), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111120"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5599), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5599), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111121"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5602), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5602), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111122"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5605), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5605), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111123"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5608), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5608), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111124"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5619), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5620), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111125"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5622), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5623), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111126"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5625), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5626), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111127"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5628), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5629), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111128"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5632), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5632), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111129"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5635), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5635), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111130"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5638), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5639), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111131"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5641), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5642), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111132"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5646), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5646), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111133"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5649), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5649), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111134"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5652), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5652), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111135"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5655), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5655), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111136"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5658), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5658), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111137"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5665), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5665), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111138"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5668), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5668), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111139"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5671), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5671), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111140"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5675), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5676), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "ServiceType",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111141"),
                columns: new[] { "CreatedTime", "LastUpdatedTime" },
                values: new object[] { new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5678), new TimeSpan(0, 7, 0, 0, 0)), new DateTimeOffset(new DateTime(2025, 6, 21, 17, 9, 40, 842, DateTimeKind.Unspecified).AddTicks(5679), new TimeSpan(0, 7, 0, 0, 0)) });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "3334f35a-35a9-4e1e-a291-a9a1f08d9f9b", "AQAAAAIAAYagAAAAEAsIMGe8JzJxoVowl91zXH6+ld6aLdyY+MJD6lXh72S+W8Fm3FUngVLfWeaqtvhGsg==", "8b8ffd24-8be4-4355-932e-1b9343079208" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "1d4c48e9-0004-4353-8329-75793fcc8d8d", "AQAAAAIAAYagAAAAEK8pLhynYpSC0oG6JKyhtCnnpwG3T/Jqhg/yTPTPa8bWHfUlg8lO8VzY9KQy163j3w==", "2bbdeba2-637b-4b8d-b0bc-14cbdecdd648" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "Id",
                keyValue: new Guid("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
                columns: new[] { "ConcurrencyStamp", "PasswordHash", "SecurityStamp" },
                values: new object[] { "be5173cf-16eb-439e-872a-3d631c89cd52", "AQAAAAIAAYagAAAAEGvl1M4QP70679Yu9ziq7a5Dl4/p6/7rMjE2pHK3+CgHomJugDb1kLotZjU2uA5dAg==", "331dfdba-8e09-4f0f-99e5-e1a024c9b224" });
        }
    }
}
