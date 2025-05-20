namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class NotificationConfig : IEntityTypeConfiguration<Notification>
	{
		public void Configure(EntityTypeBuilder<Notification> builder)
		{
			builder.ToTable("Notification");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Title)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Content)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.IsRead)
				.HasColumnType("bit")
				.IsRequired();
			builder.Property(x => x.RelateName)
				.HasMaxLength(100);
			builder.Property(x => x.RelateId)
				.HasMaxLength(255);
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
				.WithMany(x => x.Notifications)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
