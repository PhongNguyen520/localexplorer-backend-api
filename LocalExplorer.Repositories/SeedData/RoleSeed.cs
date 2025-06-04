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



			modelBuilder.Entity<IdentityUserRole<Guid>>().HasData(
				new IdentityUserRole<Guid>
				{
					UserId = Guid.Parse("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
					RoleId = Guid.Parse("11111111-1111-1111-1111-000000000001")
				},
				new IdentityUserRole<Guid>
				{
					UserId = Guid.Parse("8f131a96-3ac6-4929-ae29-57b6d5a3bbc2"),
					RoleId = Guid.Parse("11111111-1111-1111-1111-000000000002")
				},
				new IdentityUserRole<Guid>
				{
					UserId = Guid.Parse("dc8fb61c-2da4-4de3-928d-3e6d8b96df36"),
					RoleId = Guid.Parse("11111111-1111-1111-1111-000000000003")
				}
			);
		}
	}
}
