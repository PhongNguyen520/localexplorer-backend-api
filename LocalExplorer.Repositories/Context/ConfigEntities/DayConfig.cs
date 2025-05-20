namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class DayConfig : IEntityTypeConfiguration<Day>
	{
		public void Configure(EntityTypeBuilder<Day> builder)
		{
			builder.ToTable("Day");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Title)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.DateTime)
				.HasColumnType("datetime")
				.IsRequired();
			builder.Property(x => x.DayNumber)
				.HasColumnType("int")
				.IsRequired();
			builder.Property(x => x.Note)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Status)
				.HasMaxLength(20)
				.IsRequired();

			builder.Property(x => x.LastUpdatedBy)
				.HasMaxLength(255);
			builder.Property(x => x.DeletedBy)
				.HasMaxLength(255);
			builder.Property(x => x.CreatedTime)
				.IsRequired();
			builder.Property(x => x.LastUpdatedTime)
				.IsRequired();
			builder.Property(x => x.DeletedTime)
				.IsRequired(false);

			#region Relationship
			builder.HasOne(x => x.Schedule)
				.WithMany(x => x.Days)
				.HasForeignKey(x => x.ScheduleId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Activities)
				.WithOne(x => x.Day)
				.HasForeignKey(x => x.DayId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
