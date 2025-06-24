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
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750766526/products/uploads/c322eb04-219a-4630-8d73-81108f0efe0b.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750766540/products/uploads/f94f233a-188e-469e-a9cc-c2d7ea6465bb.jpg",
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
                    Description = "Túi Mơ To mang phong cách bohemian nhẹ nhàng, nằm lọt thỏm giữa đồi thông. Không gian mộc mạc, âm nhạc du dương, thích hợp để chill buổi sáng hoặc ngắm hoàng hôn. Thức uống chất lượng với cà phê arabica đặc sản vùng cao nguyên. Tiệm là giấc mơ của team Reply1994 là có một quán nhỏ nhỏ xinh xinh để mời bạn bè tới chơi, ngắm nhìn thung lũng.",
                    Website = "https://www.facebook.com/tiemcaphe.tuimoto/",
                    Hightlight = "Không gian boho giữa rừng thông.@trimposition@Góc sống ảo đẹp mê ly.@trimposition@Menu nước uống đặc sắc.",
                    OpenTime = TimeOnly.Parse("06:30"),
                    CloseTime = TimeOnly.Parse("21:30"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767282/products/uploads/82fff411-5fe7-4c05-b086-3e0ca15860ac.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767286/products/uploads/95463ecd-8b1a-4091-9663-8f49535fe819.jpg",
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
                    Description = "Quán có không gian vừa phải, trang trí đơn giản và bình dân. Tuy nhiên, khá ấm cúng và sạch sẽ. Khách đến đây ăn rất đông, cả khách địa phương và khách du lịch.\r\n\r\n \r\n\r\nChất lượng chính là điều làm nên tên tuổi của Lẩu gà lá é 668, với nguồn nguyên liệu được chọn lọc kĩ lưỡng từ trang trại và các nhà cung cấp uy tín. Điểm nổi bật của lẩu gà lá é 668 là sự tinh tế trong việc lựa chọn gà quê. Những con gà tươi ngon, thịt dai và ngọt đi cùng nước dùng đậm đà hòa quyện với hương thơm của lá é tạo nên một trải nghiệm ẩm thực độc đáo, khó quên.",
                    Website = "https://www.facebook.com/KIMHOANG.TR/",
                    Hightlight = "Lẩu gà lá é đặc sản.@trimposition@Phục vụ nhanh, không phải đợi.@trimposition@Không gian rộng, thoáng.",
                    OpenTime = TimeOnly.Parse("10:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767628/products/uploads/bc5f092f-a2a9-4ab9-a691-1e429884238c.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767629/products/uploads/7530fffa-d1a4-4934-beac-ea2d4df9ff9c.jpg",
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
                    Description = "Cối Xay Gió không chỉ là tiệm bánh mì mà còn là một phần văn hóa Đà Lạt. Bánh mì nóng giòn, pate béo ngậy, cùng nhiều loại bánh ngọt được yêu thích. Bức tường vàng là điểm sống ảo nổi tiếng không thể bỏ qua. Tiệm có rất nhiều loại bánh mì với nhân ngọt và nhân mặn để bạn lựa chọn. Trong đó, bánh nhân mặn được nhiều thực khách yêu thích như: Nhân mỳ gà cay, nhân trứng ốp la, gà tỏi… Bánh ngọt thì có nhân phô mai chà bông, mứt dâu, milo… Với sự đa dạng này, chắc chắn sẽ làm hài lòng bất cứ ai ghé qua.",
                    Website = "https://www.facebook.com/cxg.vn/",
                    Hightlight = "Tường vàng check-in huyền thoại.@trimposition@Bánh mì nóng, ngon đúng vị.@trimposition@Thức uống ăn kèm đa dạng.",
                    OpenTime = TimeOnly.Parse("07:00"),
                    CloseTime = TimeOnly.Parse("21:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767856/products/uploads/5409f7fc-c696-45d0-914f-2a93d751dd80.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750767857/products/uploads/961aade8-d1a3-4100-b74b-5affa821a726.jpg",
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
                    Description = "Song May mang đến trải nghiệm ẩm thực đẳng cấp giữa thiên nhiên. Thực đơn phong phú từ các món dân dã đến đặc sản núi rừng. Không gian mở phù hợp tiệc tùng, họp mặt gia đình, doanh nghiệp. Tại Nhà hàng SongMay Đà Lạt, chúng tôi không chỉ là nơi để quý khách thưởng thức những món ăn ngon, mà còn là điểm đến lý tưởng để tham quan, ngắm cảnh và nghỉ ngơi sau những hoạt động sôi động tại Festival Hoa. Với không gian ấm cúng và dịch vụ chuyên nghiệp, chúng tôi cam kết tạo ra một trải nghiệm ẩm thực và du lịch đáng nhớ cho quý khách. Đặc biệt, để gửi lời tri ân đến quý khách hàng, chúng tôi có chương trình ưu đãi đặc biệt: Mỗi thực khách khi đến Nhà hàng SongMay Đà Lạt sẽ được tặng ngay món Best Seller của Nhà Hàng là một phần cà tím cuộn thịt chiên xù thơm ngon và hấp dẫn. Hãy đến và thưởng thức món ăn đặc biệt này cùng với chúng tôi để trải nghiệm hương vị tinh tế và độc đáo của Đà Lạt!",
                    Website = "https://www.facebook.com/SongMayDaLat/",
                    Hightlight = "Ẩm thực Việt tinh tế.@trimposition@Không gian sân vườn đồi thông.@trimposition@Phục vụ chuyên nghiệp.",
                    OpenTime = TimeOnly.Parse("09:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768006/products/uploads/1c5dbd1e-e855-42f0-a071-9f1ef71eddb0.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768007/products/uploads/50611793-ffd4-4b80-9364-3c94e15bb12b.jpg",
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
                    Id = Guid.Parse("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                    Name = "Chợ Đêm Đà Lạt",
                    Introduction = "Khu chợ nhộn nhịp, tập trung đầy đủ món ngon, đặc sản và đồ lưu niệm.",
                    Description = "Chợ Đêm Đà Lạt là địa điểm không thể bỏ qua khi đến phố núi. Từ các món ăn đường phố hấp dẫn như bánh tráng nướng, sữa đậu nành nóng, xiên nướng… đến quần áo, đặc sản, quà lưu niệm, tất cả đều có ở đây. Chợ đêm Đà Lạt còn được biết đến với cái tên thú vị \"Chợ Âm Phủ\". Đây là điểm đến nổi tiếng, thu hút du khách khi ghé thăm thành phố ngàn hoa. Điều đặc biệt và gây tò mò cho du khách chính là tên gọi có phần ma mị của khu chợ Đà Lạt này. \r\n\r\nSở dĩ có tên gọi này là bởi ngày đầu mới thành lập, nơi đây chuyên bán đồ ăn đêm với rải rác vài quán hàng rong. Khi màn đêm buông xuống, giữa màn sương lạnh của cao nguyên, vài ngọn đèn dầu le lói bập bùng mang đến cảm giác mờ mờ ảo ảo. Do đó, nhiều người đã gọi khu chợ này là “Chợ Âm Phủ”.",
                    Website = "https://www.vietnamairlines.com/nz/vi/useful-information/travel-guide/cho-dem-da-lat",
                    Hightlight = "Thiên đường ẩm thực về đêm.@trimposition@Mua đặc sản làm quà.@trimposition@Không khí náo nhiệt, vui vẻ.",
                    OpenTime = TimeOnly.Parse("17:00"),
                    CloseTime = TimeOnly.Parse("23:30"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768173/products/uploads/90bc1798-e624-48aa-b992-d24e14e8430c.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768174/products/uploads/7069db68-a9a8-47ed-bfbf-bb8e50ab4985.jpg",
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
                    Description = "Bạn đã bao giờ thưởng thức các món ăn Hàn Quốc nhưng giá lại ‘rẻ như món Việt’ chưa? Fungi Chingu Đà Lạt là hệ thống nhà hàng như vậy đấy, nằm tại 01 Nguyễn Thị Minh Khai (ngay chợ Đà Lạt, tầng trệt khách sạn Nice Dream - Hải Sơn cũ). Quán có không gian khá rộng, thoải mái. Đồ ăn ngon, nhân viên lại chu đáo, nhiệt tình nên Fungi Chingu chiếm được rất nhiều cảm tình của khách địa phương cũng như du khách trong và ngoài nước.",
                    Website = "https://dalat.vn/vi/fungichingu",
                    Hightlight = "Món Hàn chuẩn vị.@trimposition@Không gian ấm cúng, trẻ trung.@trimposition@Phục vụ chuyên nghiệp.",
                    OpenTime = TimeOnly.Parse("11:00"),
                    CloseTime = TimeOnly.Parse("22:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768388/products/uploads/4f09df54-11a1-40bc-9213-f2c3ffdeead5.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768390/products/uploads/ee1d6f67-b546-4181-93d6-23fb9d93ccba.jpg",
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
                    Description = "The Wilder Nest là một địa chỉ kết hợp homestay và quán cà phê, cách trung tâm thành phố Đà Lạt khoảng 7km nhưng lại mang một không khí hoàn toàn khác. Tránh xa cái tấp nập, chật chội của một thành phố du lịch, nơi đây là chốn bình yên, tĩnh lặng với những sắc màu thật đời thường, gần gũi. Nằm ở khu vực đèo Prenn, The Wilder-nest mang đến cảm giác tách biệt với thế giới. Cà phê pha máy chuẩn gu, không gian mở, âm nhạc nhẹ nhàng. Thích hợp đọc sách, hẹn hò hay thư giãn.",
                    Website = "https://www.facebook.com/thewildernest.dl/",
                    Hightlight = "View đồi núi cực chill.@trimposition@Cafe chất lượng, rang xay tại chỗ.@trimposition@Không gian cực kỳ yên tĩnh.",
                    OpenTime = TimeOnly.Parse("07:30"),
                    CloseTime = TimeOnly.Parse("21:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768524/products/uploads/f9d8f133-b61a-4f90-a14b-c50c07230a89.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768525/products/uploads/e4ae0a15-7429-4d18-9eb5-1cc6eb684648.jpg",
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
                    Name = "Sushi Tokyo – Nướng & Lẩu",
                    Introduction = "Quán đẹp, không gian sang trọng, có lầu 2; món Nhật & lẩu nướng ngon, phục vụ chu đáo.",
                    Description = "Quán đẹp, không gian sang trọng, có lầu 2 ngồi trệt. Ngồi trên cao ăn món nhật và nhìn xuống bên dưới rất tuyệt vời. Đi ăn cùng gia đình bạn bè người yêu là rất hợp lý. Món ăn ngon, phục vụ chu đáo tận tình. Ăn sashimi cá bạch tuộc rất tôt cho sức khoẻ. Món Lẩu cá thác lác, cá bớp rất tươi, và món nướng ướp ngon. Quán phục vụ cả lẩu và nướng, sashimi cá bạch tuộc tốt cho sức khỏe. Lẩu cá thác lác, cá bớp tươi; thịt nướng ướp đậm đà. Không gian thích hợp cho gia đình, bạn bè, người yêu.",
                    Website = null,
                    Hightlight = "Không gian sang trọng@trimposition@Phục vụ tận tình@trimposition@Món Nhật – lẩu & nướng đa dạng",
                    OpenTime = TimeOnly.Parse("10:00"),
                    CloseTime = TimeOnly.Parse("23:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768802/products/uploads/7009ab33-33d1-48ba-a12b-4caa122f4aa0.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750768804/products/uploads/751d94de-455a-4c83-b169-49808896d83b.jpg",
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
                    Id = Guid.Parse("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"),
                    Name = "Bánh Căn Nhà Chung",
                    Introduction = "Tiệm bánh căn truyền thống, nổi tiếng với topping đa dạng và nước chấm đặc biệt.",
                    Description = "Quán bánh căn Nhà Chung vốn là một trong những địa điểm được người người nhà nhà đến Đà Lạt là nhất định phải ghé qua. Bánh Căn Nhà Chung được người địa phương lẫn du khách ưa chuộng nhờ bánh căn nóng giòn, trứng gà/vịt béo ngậy ăn cùng mỡ hành và nước chấm xíu mại đặc trưng. Không gian giản dị, mộc mạc, giá bình dân.",
                    Website = "https://www.facebook.com/locduong01012000/",
                    Hightlight = "Bánh căn trứng, xíu mại ngon khó cưỡng.@trimposition@Phục vụ nhanh, giá rẻ.@trimposition@Gần trung tâm, dễ tìm.",
                    OpenTime = TimeOnly.Parse("06:00"),
                    CloseTime = TimeOnly.Parse("20:00"),
                    Logo = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750769015/products/uploads/f18d3a72-7585-416d-9c9d-d7529eddf628.jpg",
                    Background = "https://res.cloudinary.com/dyh0bq7xu/image/upload/v1750769016/products/uploads/3d39aa24-9c98-426c-bc92-af9ea773e06b.jpg",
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
                    Id = Guid.Parse("f9697988-cbf8-4cdd-a20f-1991f1321d70"),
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
                    Id = Guid.Parse("f628ab49-e4b4-4a69-b361-db79510ed3ca"),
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
                    Id = Guid.Parse("fb0099b3-9e02-487e-88af-5199604b9750"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 3",
                    WardCode = "26703",
                    AddressDetail = "2B Chu Văn An",
                    Latitude = 11.94276,
                    Longitude = 108.44035,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("19e7323d-b16e-4a94-8f85-ef02d17862de")
                },

                new Location
                {
                    Id = Guid.Parse("dc386c1c-23e6-4e07-8f3a-2cb9aad5e171"),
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
                    Id = Guid.Parse("dcf37d29-7eda-4d18-963b-cc447f6f6e9d"),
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
                    Id = Guid.Parse("6db7aa5d-90f3-4471-911c-e3d944bdd0e9"),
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
                    Id = Guid.Parse("e78f3f2a-2cc3-4186-98aa-641fc60c08af"),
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
                    Id = Guid.Parse("74674d08-0098-4a36-aa94-6c313bc2590e"),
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
                    Id = Guid.Parse("addf4520-1bb1-4050-9fee-5ad4303cef00"),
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
                    Id = Guid.Parse("8a394248-ed29-4f20-9b55-e37cdd3cdf5a"),
                    CountryName = "Việt Nam",
                    CountryCode = "VN",
                    ProvinceName = "Lâm Đồng",
                    ProvinceCode = "68",
                    DistrictName = "Thành phố Đà Lạt",
                    DistrictCode = "661",
                    WardName = "Phường 2",
                    WardCode = "26732",
                    AddressDetail = "277–279 Phan Đình Phùng",
                    Latitude = 11.94200,
                    Longitude = 108.44300,
                    Status = Status.Active.ToString(),
                    BusinessId = Guid.Parse("89c5e57c-621a-4de4-a75d-f72e2361c9f2")
                }
            );

            modelBuilder.Entity<BusinessService>().HasData(
                new BusinessService
                {
                    Id = Guid.Parse("a1b11111-1111-1111-1111-111111111111"),
                    BusinessId = Guid.Parse("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111113"), // Đồ uống
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("a1b11111-1111-1111-1111-111111111112"),
                    BusinessId = Guid.Parse("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ăn uống
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("a1b11111-1111-1111-1111-111111111113"),
                    BusinessId = Guid.Parse("c5404aad-65ea-45cd-8a48-3c9021f006c9"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111125"), // Giải trí
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("a2b22222-2222-2222-2222-222222222211"),
                    BusinessId = Guid.Parse("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111113"), // Đồ uống
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("a2b22222-2222-2222-2222-222222222212"),
                    BusinessId = Guid.Parse("8e1bfa18-90a0-4a63-96c1-fb020dde98d1"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111125"), // Giải trí
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("a2b22222-2222-2222-2222-222222222213"),
                    BusinessId = Guid.Parse("19e7323d-b16e-4a94-8f85-ef02d17862de"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("e1e11111-1111-1111-1111-111111111112"),
                    BusinessId = Guid.Parse("5f9f19a1-4b91-4b8c-8b72-33cc58dc2de5"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("e2e22222-1111-1111-1111-111111111111"),
                    BusinessId = Guid.Parse("7743f1a5-56a1-4e92-9f1e-8a8915ef9ec0"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000001"),
                    BusinessId = Guid.Parse("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000002"),
                    BusinessId = Guid.Parse("a2e29e90-6a75-4042-bb32-89d7bb0dbe32"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111123"), // Mua sắm - đặc sản
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000004"),
                    BusinessId = Guid.Parse("70fa81fd-33b4-46f7-8938-9c41592917b2"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000005"),
                    BusinessId = Guid.Parse("4d95c9de-3f6a-4303-b24c-63c26113eb4b"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111113"), // Cà phê, trà & thức uống
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000006"),
                    BusinessId = Guid.Parse("89c5e57c-621a-4de4-a75d-f72e2361c9f2"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Ẩm thực
                    Status = Status.Active.ToString(),
                },
                new BusinessService
                {
                    Id = Guid.Parse("11111111-0000-0000-0000-000000000007"),
                    BusinessId = Guid.Parse("ab3bd170-5e40-4d6d-8f5b-6eab16f8dc58"),
                    ServiceTypeId = Guid.Parse("11111111-1111-1111-1111-111111111112"), // Nhà hàng
                    Status = Status.Active.ToString(),
                }
            );
        }
    }
}
