namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class EventConfig : IEntityTypeConfiguration<Event>
	{
		public void Configure(EntityTypeBuilder<Event> builder)
		{
			builder.ToTable("Event");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(1000)
				.IsRequired();
			builder.Property(x => x.Image)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.StartDate)
				.HasColumnType("datetime")
				.IsRequired();
			builder.Property(x => x.EndDate)
				.HasColumnType("datetime")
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
			builder.HasOne(x => x.Business)
				.WithMany(x => x.Events)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
