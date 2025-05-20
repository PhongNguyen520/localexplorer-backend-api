namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ScheduleConfig : IEntityTypeConfiguration<Schedule>
	{
		public void Configure(EntityTypeBuilder<Schedule> builder)
		{
			builder.ToTable("Schedule");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(1000)
				.IsRequired(); 
			builder.Property(x => x.StartDate)
				.HasColumnType("datetime")
				.IsRequired();
			builder.Property(x => x.EndDate)
				.HasColumnType("datetime")
				.IsRequired();
			builder.Property(x => x.Budget)
				.HasColumnType("decimal(12,2)")
				.IsRequired();
			builder.Property(x => x.Vehicle)
				.HasMaxLength(50)
				.IsRequired();
			builder.Property(x => x.Destination)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.MemberNumber)
				.HasColumnType("int")
				.IsRequired();
			builder.Property(x => x.Accommodation)
				.HasMaxLength(50)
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
			builder.HasOne(x => x.User)
				.WithMany(x => x.Schedules)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Days)
				.WithOne(x => x.Schedule)
				.HasForeignKey(x => x.ScheduleId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
