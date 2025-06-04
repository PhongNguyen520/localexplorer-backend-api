using LocalExplorer.Repositories.Entities;

namespace LocalExplorer.Repositories.SeedData
{
	public static class ScheduleSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{

			var hasher = new PasswordHasher<IdentityUser>();

			modelBuilder.Entity<User>().HasData(
				new User
				{
					Id = Guid.Parse("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"),
					FirstName = "Vo",
					LastName = "Tam",
					Avatar = null,
					Gender = GenderEnum.Female.ToString(),
					PhoneNumber = "0988888888",
					PhoneNumberConfirmed = true,
					DOB = DateTime.Parse("2003-01-01"),
					Status = UserStatus.Active.ToString(),
					ScheduleCount = 0,
					UserName = "traveler@gmail.com",
					NormalizedUserName = "TRAVELER@GMAIL.COM",
					Email = "traveler@gmail.com",
					NormalizedEmail = "TRAVELER@GMAIL.COM",
					EmailConfirmed = true,
					PasswordHash = hasher.HashPassword(null, "Traveler@123"),
					SecurityStamp = Guid.NewGuid().ToString("D"),
					ConcurrencyStamp = Guid.NewGuid().ToString("D")
				}
			);

			modelBuilder.Entity<Schedule>().HasData(
				new Schedule
				{
					Id = Guid.Parse("48d2873b-d9ec-4f7f-af56-a62d89400c0d"),
					Name = "Hành trình khám phá Đà Lạt",
					Description = "Chuyến đi 3 ngày 2 đêm tại thành phố sương mù.",
					CreatedTime = DateTime.UtcNow,
					StartDate = new DateTime(2025, 7, 10),
					EndDate = new DateTime(2025, 7, 12),
					Budget = 5000000,
					Vehicle = "Xe máy",
					Destination = "Đà Lạt",
					MemberNumber = 4,
					Accommodation = "Khách sạn Tulip 3",
					Status = Status.Active.ToString(),
					UserId = Guid.Parse("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2")
				},
				new Schedule
				{
					Id = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08"),
					Name = "Phượt Tây Bắc",
					Description = "Chuyến đi phượt 5 ngày đến các tỉnh vùng cao Tây Bắc.",
					CreatedTime = DateTime.UtcNow,
					StartDate = new DateTime(2025, 9, 1),
					EndDate = new DateTime(2025, 9, 5),
					Budget = 8000000,
					Vehicle = "Ô tô",
					Destination = "Hà Giang - Lào Cai - Yên Bái",
					MemberNumber = 6,
					Accommodation = "Nhà nghỉ + Homestay",
					Status = Status.Active.ToString(),
					UserId = Guid.Parse("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2")
				}
			);

			modelBuilder.Entity<Day>().HasData(
				// Schedule 1: Đà Lạt (3 ngày)
				new Day
				{
					Id = Guid.Parse("aaaa1111-0000-0000-0000-000000000001"),
					Title = "Ngày 1 - Đến Đà Lạt",
					DateTime = new DateTime(2025, 7, 10),
					DayNumber = 1,
					Note = "Khởi hành từ Sài Gòn, đến Đà Lạt buổi chiều.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("48d2873b-d9ec-4f7f-af56-a62d89400c0d")
				},
				new Day
				{
					Id = Guid.Parse("aaaa1111-0000-0000-0000-000000000002"),
					Title = "Ngày 2 - Tham quan",
					DateTime = new DateTime(2025, 7, 11),
					DayNumber = 2,
					Note = "Đi thung lũng Tình Yêu, Langbiang, Hồ Xuân Hương.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("48d2873b-d9ec-4f7f-af56-a62d89400c0d")
				},
				new Day
				{
					Id = Guid.Parse("aaaa1111-0000-0000-0000-000000000003"),
					Title = "Ngày 3 - Trở về",
					DateTime = new DateTime(2025, 7, 12),
					DayNumber = 3,
					Note = "Trả phòng và về lại TP.HCM.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("48d2873b-d9ec-4f7f-af56-a62d89400c0d")
				},

				// Schedule 2: Tây Bắc (5 ngày)
				new Day
				{
					Id = Guid.Parse("bbbb2222-0000-0000-0000-000000000001"),
					Title = "Ngày 1 - Xuất phát từ Hà Nội",
					DateTime = new DateTime(2025, 9, 1),
					DayNumber = 1,
					Note = "Di chuyển từ Hà Nội đến Hà Giang.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08")
				},
				new Day
				{
					Id = Guid.Parse("bbbb2222-0000-0000-0000-000000000002"),
					Title = "Ngày 2 - Đồng Văn",
					DateTime = new DateTime(2025, 9, 2),
					DayNumber = 2,
					Note = "Khám phá cao nguyên đá, phố cổ Đồng Văn.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08")
				},
				new Day
				{
					Id = Guid.Parse("bbbb2222-0000-0000-0000-000000000003"),
					Title = "Ngày 3 - Mèo Vạc",
					DateTime = new DateTime(2025, 9, 3),
					DayNumber = 3,
					Note = "Đèo Mã Pí Lèng, chợ phiên Mèo Vạc.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08")
				},
				new Day
				{
					Id = Guid.Parse("bbbb2222-0000-0000-0000-000000000004"),
					Title = "Ngày 4 - Sa Pa",
					DateTime = new DateTime(2025, 9, 4),
					DayNumber = 4,
					Note = "Di chuyển sang Sa Pa, nghỉ dưỡng.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08")
				},
				new Day
				{
					Id = Guid.Parse("bbbb2222-0000-0000-0000-000000000005"),
					Title = "Ngày 5 - Về lại Hà Nội",
					DateTime = new DateTime(2025, 9, 5),
					DayNumber = 5,
					Note = "Kết thúc hành trình.",
					Status = Status.Active.ToString(),
					ScheduleId = Guid.Parse("100c6276-88ab-4e6a-8363-04993ad78a08")
				}
			);

			modelBuilder.Entity<Activity>().HasData(
				// Schedule 1: Đà Lạt Day 1
				new Activity
				{
					Id = Guid.Parse("d13c6af7-e398-48aa-b6cf-7675f325048f"),
					Timeline = new TimeOnly(5, 0),
					Description = "Khởi hành, check in tại Khách sạn Tulip 3",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000001"),
					ActivityTypeId = Guid.Parse("77777777-7777-7777-7777-777777777777")
				},
				new Activity
				{
					Id = Guid.Parse("ece31154-b334-42e2-b3aa-d7ccda0f5086"),
					Timeline = new TimeOnly(12, 0),
					Description = "Dạo quanh Đà Lạt: Thung lũng Tình yêu, Vườn Dâu, Cối Xay Gió",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000001"),
					ActivityTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444")
				},
				// Schedule 1: Đà Lạt Day 2
				new Activity
				{
					Id = Guid.Parse("66b1fe23-8834-4496-a223-486bea383416"),
					Timeline = new TimeOnly(9, 0),
					Description = "Đi ăn sáng ở Nhà hàng chay An Lạc",
					Status = Status.Active.ToString(),
					BusinessId = Guid.Parse("acea337f-a6f6-434d-b7fd-6faf3941c04b"),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000002"),
					ActivityTypeId = Guid.Parse("11111111-1111-1111-1111-111111111111")
				},
				new Activity
				{
					Id = Guid.Parse("6ed054ca-c2ee-4b89-802f-017a2f468d19"),
					Timeline = new TimeOnly(10, 0),
					Description = "Chụp ảnh ở làng hoa Vạn Thành",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000002"),
					ActivityTypeId = Guid.Parse("77777777-7777-7777-7777-777777777777")
				},
				// Schedule 1: Đà Lạt Day 3
				new Activity
				{
					Id = Guid.Parse("2fc00e84-8389-4e0b-a692-2a3a64403021"),
					Timeline = new TimeOnly(11, 0),
					Description = "Đi mua quà lưu niệm",
					Status = Status.Active.ToString(),
					BusinessId = Guid.Parse("b8d6ece3-6439-4856-b018-5036b37edce2"),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000003"),
					ActivityTypeId = Guid.Parse("55555555-5555-5555-5555-555555555555")
				},
				new Activity
				{
					Id = Guid.Parse("cad13ad6-d1f6-4efa-8106-418a7203beef"),
					Timeline = new TimeOnly(14, 0),
					Description = "Nghỉ ngơi tại khach sạn và check out",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("aaaa1111-0000-0000-0000-000000000003"),
					ActivityTypeId = Guid.Parse("66666666-6666-6666-6666-666666666666")
				},
				// Schedule 2: Tây Bắc Day 1
				new Activity
				{
					Id = Guid.Parse("b6d2ff0d-47d7-48b8-a231-d0aa48fe0b26"),
					Timeline = new TimeOnly(8, 0),
					Description = "Khởi hành đi Tây Bắc",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000001"),
					ActivityTypeId = Guid.Parse("77777777-7777-7777-7777-777777777777")
				},
				new Activity
				{
					Id = Guid.Parse("75cc3e02-24f2-4716-8224-6087fdcefead"),
					Timeline = new TimeOnly(14, 0),
					Description = "Tham quan chợ phiên vùng cao",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000001"),
					ActivityTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444")
				},
				// Schedule 2: Tây Bắc Day 2
				new Activity
				{
					Id = Guid.Parse("fb262bab-0354-4872-8644-6c08b3ddc063"),
					Timeline = new TimeOnly(11, 0),
					Description = "Ăn trưa với món đặc sản Tây Bắc",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000002"),
					ActivityTypeId = Guid.Parse("22222222-2222-2222-2222-222222222222")
				},
				new Activity
				{
					Id = Guid.Parse("adabfaed-3e90-482d-a4d6-1fa19824642a"),
					Timeline = new TimeOnly(15, 0),
					Description = "Tham quan bản làng dân tộc",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000002"),
					ActivityTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444")
				},
				// Schedule 2: Tây Bắc Day 3
				new Activity
				{
					Id = Guid.Parse("7df73f1c-daa9-43a6-b210-754964446255"),
					Timeline = new TimeOnly(7, 0),
					Description = "Leo núi và ngắm cảnh Tây Bắc",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000003"),
					ActivityTypeId = Guid.Parse("77777777-7777-7777-7777-777777777777")
				},
				new Activity
				{
					Id = Guid.Parse("e601e7f4-66db-4149-80bf-a007456b6d2d"),
					Timeline = new TimeOnly(10, 0),
					Description = "Thưởng thức văn hóa cồng chiêng",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000003"),
					ActivityTypeId = Guid.Parse("44444444-4444-4444-4444-444444444444")
				},
				// Schedule 2: Tây Bắc Day 4
				new Activity
				{
					Id = Guid.Parse("966e74f1-0507-48ec-84de-7071f9282de4"),
					Timeline = new TimeOnly(19, 0),
					Description = "Ăn tối tại nhà hàng địa phương",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000004"),
					ActivityTypeId = Guid.Parse("33333333-3333-3333-3333-333333333333")
				},
				new Activity
				{
					Id = Guid.Parse("bfa8e007-8cc8-4927-89b3-508c511cddc1"),
					Timeline = new TimeOnly(21, 0),
					Description = "Nghỉ ngơi tại homestay Tây Bắc",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000004"),
					ActivityTypeId = Guid.Parse("66666666-6666-6666-6666-666666666666")
				},
				// Schedule 2: Tây Bắc Day 5
				new Activity
				{
					Id = Guid.Parse("1ca071c7-ba61-40eb-a5a5-fcf7ce4a3ec8"),
					Timeline = new TimeOnly(11, 0),
					Description = "Dọn dẹp hành lý, kết thúc chuyén đi",
					Status = Status.Active.ToString(),
					DayId = Guid.Parse("bbbb2222-0000-0000-0000-000000000005"),
					ActivityTypeId = Guid.Parse("77777777-7777-7777-7777-777777777777")
				}
			);
		}
	}
}
