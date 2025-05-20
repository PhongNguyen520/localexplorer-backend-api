namespace LocalExplorer.Repositories.SeedData
{
	public class AdminAccountSeed
	{
		public static void Seed(ModelBuilder modelBuilder)
		{
			var hasher = new PasswordHasher<IdentityUser>();

			modelBuilder.Entity<User>().HasData(
				new User
				{
					Id = Guid.Parse("fb29f040-076a-4c6f-bb92-b2dc9fd1c6cd"),
					FirstName = "Local Explorer",
					LastName = "Admin",
					Avatar = "https://png.pngtree.com/png-vector/20220628/ourmid/pngtree-user-profile-avatar-vector-admin-png-image_5289693.png",
					Gender = GenderEnum.Other.ToString(),
					PhoneNumber = "0902322909",
					PhoneNumberConfirmed = true,
					DOB = DateTime.Parse("2000-01-01"),
					Status = UserStatus.Active.ToString(),
					ScheduleCount = 0,
					UserName = "admin@gmail.com",
					NormalizedUserName = "ADMIN@GMAIL.COM",
					Email = "admin@gmail.com",
					NormalizedEmail = "ADMIN@GMAIL.COM",
					EmailConfirmed = true,
					PasswordHash = hasher.HashPassword(null, "Admin@123"),
					SecurityStamp = Guid.NewGuid().ToString("D"),
					ConcurrencyStamp = Guid.NewGuid().ToString("D")
				}
			);
		}
	}
}
