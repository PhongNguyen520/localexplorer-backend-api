namespace LocalExplorer.Repositories.SeedData
{
	public class RoleSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<IdentityRole<Guid>>().HasData(
				new IdentityRole<Guid>
				{
					Id = Guid.Parse("11111111-1111-1111-1111-000000000001"),
					Name = "Admin",
					NormalizedName = "ADMIN"
				},
				new IdentityRole<Guid>
				{
					Id = Guid.Parse("11111111-1111-1111-1111-000000000002"),
					Name = "Traveler",
					NormalizedName = "TRAVELER"
				},
				new IdentityRole<Guid>
				{
					Id = Guid.Parse("11111111-1111-1111-1111-000000000003"),
					Name = "Business",
					NormalizedName = "BUSINESS"
				}
			);
		}
	}
}
