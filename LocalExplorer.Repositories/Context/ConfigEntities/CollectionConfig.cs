namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class CollectionConfig : IEntityTypeConfiguration<Collection>
	{
		public void Configure(EntityTypeBuilder<Collection> builder)
		{
			builder.ToTable("Collection");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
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
			builder.HasOne(x => x.User)
				.WithMany(x => x.Collections)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Bookmarks)
				.WithOne(x => x.Collection)
				.HasForeignKey(x => x.CollectionId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
