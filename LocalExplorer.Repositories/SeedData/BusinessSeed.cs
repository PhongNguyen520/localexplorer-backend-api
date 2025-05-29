namespace LocalExplorer.Repositories.SeedData
{
	public static class BusinessSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			var hasher = new PasswordHasher<IdentityUser>();

			modelBuilder.Entity<User>().HasData(
				new User
				{
					Id = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
					FirstName = "Hoang",
					LastName = "Lieu",
					Avatar = null,
					Gender = GenderEnum.Female.ToString(),
					PhoneNumber = "0999999999",
					PhoneNumberConfirmed = true,
					DOB = DateTime.Parse("1980-01-01"),
					Status = UserStatus.Active.ToString(),
					ScheduleCount = 0,
					UserName = "business@gmail.com",
					NormalizedUserName = "BUSINESS@GMAIL.COM",
					Email = "business@gmail.com",
					NormalizedEmail = "BUSINESS@GMAIL.COM",
					EmailConfirmed = true,
					PasswordHash = hasher.HashPassword(null, "Business@123"),
					SecurityStamp = Guid.NewGuid().ToString("D"),
					ConcurrencyStamp = Guid.NewGuid().ToString("D")
				}
			);

			modelBuilder.Entity<Business>().HasData(
				new Business
				{
					Id = Guid.Parse("4fcc3f44-7d42-4f78-96a7-173e6b491dd4"),
					Name = "Riverside Coffee",
					Introduction = "Quán cà phê view sông cực chill tại Đà Nẵng",
					Description = "Không gian rộng rãi, thoáng mát với đồ uống chất lượng. Phù hợp để hẹn hò, làm việc hoặc thư giãn.",
					Website = "https://riversidecoffee.vn",
					Hightlight = "View sông, không gian mở, cà phê rang xay tại chỗ.@trimposition@Cà phê rang xay nguyên chất, đậm vị Việt.@trimposition@Không gian decor vintage, ấm cúng như ở nhà.",
					OpenTime = TimeOnly.Parse("07:00"),
					CloseTime = TimeOnly.Parse("22:00"),
					AvgRating = 0,
					TotalFeedback = 0,
					ExpiredTime = DateTime.Parse("2030-01-01"),
					Status = Status.Active.ToString(),
					UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
					PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
				},
				new Business
				{
					Id = Guid.Parse("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
					Name = "Nhà hàng chay An Lạc",
					Introduction = "Ẩm thực chay thanh đạm, thuần Việt giữa lòng Sài Gòn",
					Description = "Phục vụ hơn 50 món chay với không gian yên tĩnh, thích hợp cho gia đình và nhóm bạn.",
					Website = null,
					Hightlight = "Buffet chay, không gian thiền, nguyên liệu sạch",
					OpenTime = TimeOnly.Parse("10:00"),
					CloseTime = TimeOnly.Parse("21:00"),
					AvgRating = 0,
					TotalFeedback = 0,
					ExpiredTime = DateTime.Parse("2030-01-01"),
					Status = Status.Active.ToString(),
					UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
					PricingPlanId = Guid.Parse("22222222-6666-6666-6666-666666666666")
				},
				new Business
				{
					Id = Guid.Parse("b8d6ece3-6439-4856-b018-5036b37edce2"),
					Name = "Làng Du Lịch Sinh Thái Tre Việt",
					Introduction = "Trải nghiệm miền quê yên bình chỉ cách TP.HCM 30 phút",
					Description = "Có hồ bơi, chèo thuyền kayak, ăn uống và nhiều hoạt động ngoài trời. Phù hợp cho nhóm bạn và gia đình.",
					Website = "https://treviet.vn",
					Hightlight = "Chèo thuyền, không khí trong lành, buffet miền Tây",
					OpenTime = TimeOnly.Parse("08:00"),
					CloseTime = TimeOnly.Parse("17:00"),
					AvgRating = 0,
					TotalFeedback = 0,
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
					ProvinceName = "TP. Hồ Chí Minh",
					ProvinceCode = "79",
					DistrictName = "Quận 1",
					DistrictCode = "760",
					WardName = "Phường Bến Nghé",
					WardCode = "26734",
					AddressDetail = "45 Nguyễn Du",
					Latitude = 10.777,
					Longitude = 106.700,
					Status = Status.Active.ToString(),
					BusinessId = Guid.Parse("4fcc3f44-7d42-4f78-96a7-173e6b491dd4")
				},
				new Location
				{
					Id = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb"),
					CountryName = "Việt Nam",
					CountryCode = "VN",
					ProvinceName = "Đà Nẵng",
					ProvinceCode = "48",
					DistrictName = "Quận Hải Châu",
					DistrictCode = "490",
					WardName = "Phường Phước Ninh",
					WardCode = "20110",
					AddressDetail = "123 Trần Hưng Đạo",
					Latitude = 16.061,
					Longitude = 108.231,
					Status = Status.Active.ToString(),
					BusinessId = Guid.Parse("acea337f-a6f6-434d-b7fd-6faf3941c04b")
				},
				new Location
				{
					Id = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc"),
					CountryName = "Việt Nam",
					CountryCode = "VN",
					ProvinceName = "Đồng Nai",
					ProvinceCode = "75",
					DistrictName = "Huyện Nhơn Trạch",
					DistrictCode = "754",
					WardName = "Xã Phú Hữu",
					WardCode = "26749",
					AddressDetail = "25/5A Phan Văn Đáng",
					Latitude = 10.703,
					Longitude = 106.835,
					Status = Status.Active.ToString(),
					BusinessId = Guid.Parse("b8d6ece3-6439-4856-b018-5036b37edce2")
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
