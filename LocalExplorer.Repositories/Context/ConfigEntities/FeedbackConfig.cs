namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class FeedbackConfig : IEntityTypeConfiguration<Feedback>
	{
		public void Configure(EntityTypeBuilder<Feedback> builder)
		{
			builder.ToTable("Feedback");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Title)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Content)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.Rating)
				.HasColumnType("int")
				.IsRequired();
			builder.Property(x => x.Response)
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
				.WithMany(x => x.Feedbacks)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(x => x.Business)
				.WithMany(x => x.Feedbacks)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Images)
				.WithOne(x => x.Feedback)
				.HasForeignKey(x => x.FeedbackId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
