namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ActivityTypeConfig : IEntityTypeConfiguration<ActivityType>
	{
		public void Configure(EntityTypeBuilder<ActivityType> builder)
		{
			builder.ToTable("ActivityTypes");

			builder.HasKey(u => u.Id);

			builder.Property(u => u.Name)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(u => u.Description)
				.HasMaxLength(100)
				.IsRequired();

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

			builder.HasMany(u => u.Activities)
				.WithOne(t => t.ActivityType)
				.HasForeignKey(t => t.ActivityTypeId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
