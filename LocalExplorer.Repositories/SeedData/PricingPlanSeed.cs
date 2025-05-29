namespace LocalExplorer.Repositories.SeedData
{
	public static class PricingPlanSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<PricingPlan>().HasData(
				new PricingPlan
				{
					Id = Guid.Parse("22222222-1111-1111-1111-111111111111"),
					Name = "Traveler Free",
					Level = 1,
					Fee = 0,
					Target = RoleEnum.Traveler.ToString(),
					Features = "Tạo tối đa 3 lịch trình",
					Schedule = 3,
					Status = Status.Active.ToString()
				},
				new PricingPlan
				{
					Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
					Name = "Traveler Plus",
					Level = 2,
					Fee = 29000,
					Target = RoleEnum.Traveler.ToString(),
					Features = "Cộng thêm 5 lần tạo lịch trình",
					Schedule = 5,
					Status = Status.Active.ToString()
				},
				new PricingPlan
				{
					Id = Guid.Parse("22222222-3333-3333-3333-333333333333"),
					Name = "Traveler Unlimited",
					Level = 3,
					Fee = 49000,
					Target = RoleEnum.Traveler.ToString(),
					Features = "Cộng thêm 10 lần tạo lịch trình",
					Schedule = 10,
					Status = Status.Active.ToString()
				},
				new PricingPlan
				{
					Id = Guid.Parse("22222222-4444-4444-4444-444444444444"),
					Name = "Basic Business",
					Level = 1,
					Fee = 29000,
					Target = RoleEnum.Business.ToString(),
					Features = "Hiển thị trong tìm kiếm cơ bản",
					Schedule = 0,
					Status = Status.Active.ToString()
				},
				new PricingPlan
				{
					Id = Guid.Parse("22222222-5555-5555-5555-555555555555"),
					Name = "Standard Business",
					Level = 2,
					Fee = 99000,
					Target = RoleEnum.Business.ToString(),
					Features = "Hiển thị nổi bật và gợi ý khu vực",
					Schedule = 0,
					Status = Status.Active.ToString()
				},
				new PricingPlan
				{
					Id = Guid.Parse("22222222-6666-6666-6666-666666666666"),
					Name = "Premium Business",
					Level = 3,
					Fee = 299000,
					Target = RoleEnum.Business.ToString(),
					Features = "Quảng cáo toàn hệ thống, ưu tiên hỗ trợ",
					Schedule = 0,
					Status = Status.Active.ToString()
				}
			);
		}
	}
}
