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
					Name = "Laptop",
					Description = "Các loại laptop"
				},
				new ActivityType
				{
					Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
					Name = "Smartphone",
					Description = "Các loại điện thoại"
				}
			);
		}
	}
}
