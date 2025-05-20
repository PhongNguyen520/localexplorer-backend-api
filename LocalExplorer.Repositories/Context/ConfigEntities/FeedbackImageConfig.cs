namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class FeedbackImageConfig : IEntityTypeConfiguration<FeedbackImage>
	{
		public void Configure(EntityTypeBuilder<FeedbackImage> builder)
		{
			builder.ToTable("FeedbackImage");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.ImageUrl)
				.HasMaxLength(255)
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
			builder.HasOne(x => x.Feedback)
				.WithMany(x => x.Images)
				.HasForeignKey(x => x.FeedbackId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
