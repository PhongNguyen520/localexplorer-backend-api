namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ActivityConfig : IEntityTypeConfiguration<Activity>
	{
		public void Configure(EntityTypeBuilder<Activity> builder)
		{
			builder.ToTable("Activity");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Timeline)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(x => x.Description)
				.HasMaxLength(100)
				.IsRequired(false);

			builder.Property(x => x.Cost)
				.HasColumnType("decimal(18,2)")
				.IsRequired(false);

			builder.Property(x => x.Note)
				.HasMaxLength(100)
				.IsRequired(false);

			builder.Property(x => x.BusinessId)
				.HasMaxLength(100)
				.IsRequired(false);

			builder.Property(x => x.Status)
				.HasMaxLength(20)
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

			builder.HasOne(x => x.Day)
				.WithMany(x => x.Activities)
				.HasForeignKey(x => x.DayId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(x => x.ActivityType)
				.WithMany(x => x.Activities)
				.HasForeignKey(x => x.ActivityTypeId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
