namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class UserConfig : IEntityTypeConfiguration<User>
	{
		public void Configure(EntityTypeBuilder<User> builder)
		{
			builder.ToTable("User");

			builder.HasKey(u => u.Id);

			builder.Property(u => u.FirstName)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(u => u.LastName)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(u => u.Email)
				.HasMaxLength(255)
				.IsRequired();

			builder.Property(u => u.PhoneNumber)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(u => u.Avatar)
				.HasMaxLength(500)
				.IsRequired(false);

			builder.Property(u => u.Status)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(u => u.Gender)
				.HasMaxLength(10)
				.IsRequired();

			builder.Property(u => u.ScheduleCount)
				.HasColumnType("int")
				.IsRequired();

			builder.Property(u => u.DOB)
				.HasColumnType("datetime")
				.IsRequired();

			builder.Property(u => u.LastUpdatedBy)
				.HasMaxLength(255);
			builder.Property(u => u.DeletedBy)
				.HasMaxLength(255);
			builder.Property(u => u.CreatedTime)
				.IsRequired();
			builder.Property(u => u.LastUpdatedTime)
				.IsRequired();
			builder.Property(u => u.DeletedTime)
				.IsRequired(false);

			builder.HasMany(u => u.Transactions)
				.WithOne(t => t.User)
				.HasForeignKey(t => t.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Notifications)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Feedbacks)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Collections)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Businesses)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Schedules)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(u => u.Reports)
				.WithOne(n => n.User)
				.HasForeignKey(n => n.UserId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
