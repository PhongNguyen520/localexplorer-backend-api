using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Repositories.SeedData
{
    public static class BigDataSeed
    {
        public static void Seed(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Business>().HasData(
                new Business
                {
                    Id = Guid.Parse("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                    Name = "Đà Lạt View Coffee",
                    Introduction = "Đà Lạt View là địa điểm check-in phong cách Nhật, coffee, nhà hàng và cho thuê đồ Kimono_Yukata. Không gian tại Đà Lạt View được chia thành nhiều sảnh khác nhau, mỗi không gian có một đặc trưng riêng biệt.",
                    Description = "Đà Lạt nơi tôi sinh ra và lớn lên vừa đủ an nhiên để cho tôi một khoảng lặng sau những năm tháng bon chen tại thành phố Sài Gòn hoa lệ. Những năm tháng được sống trọn vẹn với tình yêu và đam mê của chính mình, được đi khắp bốn phương, được tiếp cận và học hỏi từ nhiều nền văn hoá… Nghề Hướng dẫn viên du lịch đã tạo cho tôi cảm hứng để quay lại Đà Lạt. Đó như “Ngày trở về” để làm điều gì đó thay lời cảm ơn với mảnh đất nơi này, cảm xúc và kỷ niệm nơi đây suốt năm tháng tôi lớn lên vẫn còn đó… vẫn phủ đầy sương vào sớm mai, vẫn lập đông sau mỗi độ thu về, vẫn những con đường dốc quanh co, vẫn những hàng thông rì rào như muốn nói điều gì đó, vẫn chạnh lòng một chút gì đó cô đơn giữa phố đông người, vẫn yêu Đà Lạt tha thiết từ tận trái tim mình. Đà Lạt View được dần hình thành với những cảm xúc như thế…",
                    Website = "https://dalatview.vn",
                    Hightlight = "View đồi núi, sống ảo cực đẹp.@trimposition@Cà phê rang xay nguyên chất, đậm vị Việt.@trimposition@Không gian decor vintage, ấm cúng như ở nhà.",
                    OpenTime = TimeOnly.Parse("06:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 50000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },
                new Business
                {
                    Id = Guid.Parse("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"),
                    Name = "Tiệm Cà Phê Túi Mơ To",
                    Introduction = "Một tiệm cà phê thơ mộng giữa rừng hoa, góc sống ảo lãng mạn và yên tĩnh.",
                    Description = "Túi Mơ To mang phong cách bohemian nhẹ nhàng, nằm lọt thỏm giữa đồi thông. Không gian mộc mạc, âm nhạc du dương, thích hợp để chill buổi sáng hoặc ngắm hoàng hôn. Thức uống chất lượng với cà phê arabica đặc sản vùng cao nguyên.",
                    Website = "https://tuimoto.cafe.vn",
                    Hightlight = "Không gian boho giữa rừng thông.@trimposition@Góc sống ảo đẹp mê ly.@trimposition@Menu nước uống đặc sắc.",
                    OpenTime = TimeOnly.Parse("06:30"),
                    CloseTime = TimeOnly.Parse("21:30"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 60000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("19e7323d-b16e-4a94-8f85-ef02d17862de"),
                    Name = "Lẩu Gà Lá É 668",
                    Introduction = "Quán lẩu gà lá é nổi tiếng, chuẩn vị Đà Lạt, không gian rộng rãi thoáng mát.",
                    Description = "Lẩu Gà Lá É 668 được nhiều du khách yêu thích nhờ nước dùng đậm đà và thịt gà ta chắc ngọt. Lá é the nhẹ làm món ăn thêm ấm bụng trong tiết trời se lạnh. Phục vụ nhanh, giá hợp lý.",
                    Website = "https://lau668.vn",
                    Hightlight = "Lẩu gà lá é đặc sản.@trimposition@Phục vụ nhanh, không phải đợi.@trimposition@Không gian rộng, thoáng.",
                    OpenTime = TimeOnly.Parse("10:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 150000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"),
                    Name = "Tiệm Bánh Cối Xay Gió",
                    Introduction = "Tiệm bánh với bức tường vàng nổi tiếng – biểu tượng check-in của Đà Lạt.",
                    Description = "Cối Xay Gió không chỉ là tiệm bánh mì mà còn là một phần văn hóa Đà Lạt. Bánh mì nóng giòn, pate béo ngậy, cùng nhiều loại bánh ngọt được yêu thích. Bức tường vàng là điểm sống ảo nổi tiếng không thể bỏ qua.",
                    Website = "https://coixaygio.vn",
                    Hightlight = "Tường vàng check-in huyền thoại.@trimposition@Bánh mì nóng, ngon đúng vị.@trimposition@Thức uống ăn kèm đa dạng.",
                    OpenTime = TimeOnly.Parse("07:00"),
                    CloseTime = TimeOnly.Parse("21:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 35000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"),
                    Name = "Nhà Hàng Song May",
                    Introduction = "Nhà hàng sân vườn cao cấp, chuyên món ăn Việt, view đồi thông thoáng đãng.",
                    Description = "Song May mang đến trải nghiệm ẩm thực đẳng cấp giữa thiên nhiên. Thực đơn phong phú từ các món dân dã đến đặc sản núi rừng. Không gian mở phù hợp tiệc tùng, họp mặt gia đình, doanh nghiệp.",
                    Website = "https://songmay.vn",
                    Hightlight = "Ẩm thực Việt tinh tế.@trimposition@Không gian sân vườn đồi thông.@trimposition@Phục vụ chuyên nghiệp.",
                    OpenTime = TimeOnly.Parse("09:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 200000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("d0288ff4-10d9-4996-89d1-3f1f93a27f01"),
                    Name = "Lò Bánh Mứt Thanh Thủy",
                    Introduction = "Nơi sản xuất và bán các loại mứt, đặc sản Đà Lạt được nhiều du khách ưa chuộng.",
                    Description = "Mứt hoa quả, rau củ sấy, nước cốt trái cây được chế biến thủ công tại chỗ, cho khách thử thoải mái trước khi mua. Giá cả rõ ràng, hợp lý, có ship toàn quốc.",
                    Website = "https://mutthanhthuy.vn",
                    Hightlight = "Thử mứt miễn phí.@trimposition@Đặc sản chính gốc Đà Lạt.@trimposition@Đóng gói đẹp, mua làm quà tiện lợi.",
                    OpenTime = TimeOnly.Parse("08:00"),
                    CloseTime = TimeOnly.Parse("20:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 80000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },
                new Business
                {
                    Id = Guid.Parse("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                    Name = "Chợ Đêm Đà Lạt",
                    Introduction = "Khu chợ nhộn nhịp, tập trung đầy đủ món ngon, đặc sản và đồ lưu niệm.",
                    Description = "Chợ Đêm Đà Lạt là địa điểm không thể bỏ qua khi đến phố núi. Từ các món ăn đường phố hấp dẫn như bánh tráng nướng, sữa đậu nành nóng, xiên nướng… đến quần áo, đặc sản, quà lưu niệm, tất cả đều có ở đây.",
                    Website = "https://cho.dalat.vn",
                    Hightlight = "Thiên đường ẩm thực về đêm.@trimposition@Mua đặc sản làm quà.@trimposition@Không khí náo nhiệt, vui vẻ.",
                    OpenTime = TimeOnly.Parse("17:00"),
                    CloseTime = TimeOnly.Parse("23:30"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 100000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("70fa81fd-33b4-46f7-8938-9c41592917b2"),
                    Name = "Fungi Chingu - Quán Nướng Hàn Quốc",
                    Introduction = "Quán nướng phong cách Hàn Quốc, nổi tiếng tại Đà Lạt với đồ ăn chất lượng và giá hợp lý.",
                    Description = "Fungi Chingu có không gian ấm cúng, menu đa dạng từ thịt nướng, tokbokki, kim chi đến lẩu Hàn Quốc. Nhân viên nhiệt tình, phục vụ nhanh. Là nơi lý tưởng để tụ tập bạn bè, gia đình.",
                    Website = "https://fungichingu.vn",
                    Hightlight = "Món Hàn chuẩn vị.@trimposition@Không gian ấm cúng, trẻ trung.@trimposition@Phục vụ chuyên nghiệp.",
                    OpenTime = TimeOnly.Parse("11:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 150000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("4d95c9de-3f6a-4303-b24c-63c26113eb4b"),
                    Name = "The Wilder-nest Café",
                    Introduction = "Quán café chill giữa rừng thông, nổi tiếng với view núi đồi và sự yên bình.",
                    Description = "Nằm ở khu vực đèo Prenn, The Wilder-nest mang đến cảm giác tách biệt với thế giới. Cà phê pha máy chuẩn gu, không gian mở, âm nhạc nhẹ nhàng. Thích hợp đọc sách, hẹn hò hay thư giãn.",
                    Website = "https://wildernest.vn",
                    Hightlight = "View đồi núi cực chill.@trimposition@Cafe chất lượng, rang xay tại chỗ.@trimposition@Không gian cực kỳ yên tĩnh.",
                    OpenTime = TimeOnly.Parse("07:30"),
                    CloseTime = TimeOnly.Parse("21:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 70000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("89c5e57c-621a-4de4-a75d-f72e2361c9f2"),
                    Name = "Quán Lẩu Băng Chuyền Tokyo BBQ",
                    Introduction = "Lẩu băng chuyền kiểu Nhật, buffet tự chọn, không giới hạn món ăn.",
                    Description = "Tokyo BBQ là điểm đến cho các tín đồ buffet lẩu – nướng. Quán có hệ thống băng chuyền hiện đại, món ăn đa dạng từ sushi, sashimi đến thịt bò Mỹ, rau củ Đà Lạt tươi ngon.",
                    Website = "https://tokyobbq.vn",
                    Hightlight = "Lẩu băng chuyền độc đáo.@trimposition@Buffet không giới hạn.@trimposition@Sạch sẽ, phục vụ nhanh.",
                    OpenTime = TimeOnly.Parse("10:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 250000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                },

                new Business
                {
                    Id = Guid.Parse("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"),
                    Name = "Bánh Căn Nhà Chung",
                    Introduction = "Tiệm bánh căn truyền thống, nổi tiếng với topping đa dạng và nước chấm đặc biệt.",
                    Description = "Bánh Căn Nhà Chung được người địa phương lẫn du khách ưa chuộng nhờ bánh căn nóng giòn, trứng gà/vịt béo ngậy ăn cùng mỡ hành và nước chấm xíu mại đặc trưng. Không gian giản dị, mộc mạc, giá bình dân.",
                    Website = "https://banhcan.dalat.vn",
                    Hightlight = "Bánh căn trứng, xíu mại ngon khó cưỡng.@trimposition@Phục vụ nhanh, giá rẻ.@trimposition@Gần trung tâm, dễ tìm.",
                    OpenTime = TimeOnly.Parse("06:00"),
                    CloseTime = TimeOnly.Parse("20:00"),
                    AvgRating = 0,
                    TotalFeedback = 0,
                    FavoriteCount = 0,
                    Cost = 40000,
                    ExpiredTime = DateTime.Parse("2030-01-01"),
                    Status = Status.Active.ToString(),
                    UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
                    PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
                }
            );
            modelBuilder.Entity<Location>().HasData(
                new Location
                {
                    Id = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 1",
                    WardCode = "26735",
                    AddressDetail = "49 Khe Sanh, Phường 10",
                    Latitude = 11.94276,
                    Longitude = 108.44035,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("c5404aad-65ea-45cd-8a48-3c9021f006c9")
                },

                new Location
                {
                    Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 3",
                    WardCode = "26736",
                    AddressDetail = "45 Đặng Thái Thân",
                    Latitude = 11.94512,
                    Longitude = 108.45789,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("8e1bfa18-90a0-4a63-96c1-fb020dde98d1")
                },

                new Location
                {
                    Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 1",
                    WardCode = "26735",
                    AddressDetail = "99 Nguyễn Văn Cừ",
                    Latitude = 11.94699,
                    Longitude = 108.44112,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5")
                },

                new Location
                {
                    Id = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 10",
                    WardCode = "26737",
                    AddressDetail = "25 Hoàng Hoa Thám",
                    Latitude = 11.94012,
                    Longitude = 108.45258,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0")
                },

                new Location
                {
                    Id = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 5",
                    WardCode = "26738",
                    AddressDetail = "90 Vạn Thành",
                    Latitude = 11.94357,
                    Longitude = 108.45321,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("d0288ff4-10d9-4996-89d1-3f1f93a27f01")
                },

                new Location
                {
                    Id = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 1",
                    WardCode = "26735",
                    AddressDetail = "Kim Cương, khu Chợ Đà Lạt",
                    Latitude = 11.94221,
                    Longitude = 108.44159,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("a2e29e90-6a75-4042-bb32-89d7bb0dbe32")
                },

                new Location
                {
                    Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 4",
                    WardCode = "26739",
                    AddressDetail = "33 Hai Bà Trưng",
                    Latitude = 11.94567,
                    Longitude = 108.44377,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("70fa81fd-33b4-46f7-8938-9c41592917b2")
                },

                new Location
                {
                    Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 10",
                    WardCode = "26737",
                    AddressDetail = "Đèo Prenn, Lâm Đồng",
                    Latitude = 11.93112,
                    Longitude = 108.43834,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("4d95c9de-3f6a-4303-b24c-63c26113eb4b")
                },

                new Location
                {
                    Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 1",
                    WardCode = "26735",
                    AddressDetail = "45 Nguyễn Du",
                    Latitude = 11.94300,
                    Longitude = 108.44100,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58")
                },

                new Location
                {
                    Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 5",
                    WardCode = "26738",
                    AddressDetail = "123 Phan Đình Phùng",
                    Latitude = 11.94150,
                    Longitude = 108.44320,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("89c5e57c-621a-4de4-a75d-f72e2361c9f2")
                }
            );

            modelBuilder.Entity<BusinessService>().HasData(
                new BusinessService
                {
                    Id = Guid.Parse("d63c2985-a8d3-4e83-bae4-08a708ef512e"),
                    BusinessId = Guid.Parse("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111113"),
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("46f90883-5b9a-44ae-83c6-d3f2a6ab2f05"),
                    BusinessId = Guid.Parse("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"),
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("3a0acf1d-4773-412d-a8bc-c5d63adc7366"),
                    BusinessId = Guid.Parse("b8d6ece3-6439-4856-b018-5036b37edce2"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"),
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("67486413-c7a5-4769-94d3-0b490c4776b2"),
                    BusinessId = Guid.Parse("b8d6ece3-6439-4856-b018-5036b37edce2"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111119"),
                    Status = Status.Active.ToString(),
                }
            );
        }
    }
}
