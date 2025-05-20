namespace LocalExplorer.Repositories.SeedData
{
	public static class ActivityTypeSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<ActivityType>().HasData(
				new ActivityType
				{
					Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
					Name = "Ăn sáng",
					Description = "Bữa ăn vào buổi sáng",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
					Name = "Ăn trưa",
					Description = "Bữa ăn vào buổi trưa",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
					Name = "Ăn tối",
					Description = "Bữa ăn vào buổi tối",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("44444444-4444-4444-4444-444444444444"),
					Name = "Tham quan",
					Description = "Tham quan các điểm du lịch nổi tiếng",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("55555555-5555-5555-5555-555555555555"),
					Name = "Mua sắm",
					Description = "Dành thời gian mua sắm tại các khu chợ hoặc trung tâm thương mại",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("66666666-6666-6666-6666-666666666666"),
					Name = "Nghỉ ngơi",
					Description = "Thư giãn tại khách sạn, spa hoặc quán cà phê",
					Status = Status.Active.ToString()
				},
				new ActivityType
				{
					Id = Guid.Parse("77777777-7777-7777-7777-777777777777"),
					Name = "Hoạt động ngoài trời",
					Description = "Tham gia các hoạt động như leo núi, tắm biển, đi bộ",
					Status = Status.Active.ToString()
				}
			);
		}
	}
}
