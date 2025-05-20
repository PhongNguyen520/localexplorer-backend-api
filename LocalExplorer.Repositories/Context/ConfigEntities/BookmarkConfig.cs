namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class BookmarkConfig : IEntityTypeConfiguration<Bookmark>
	{
		public void Configure(EntityTypeBuilder<Bookmark> builder)
		{
			builder.ToTable("Bookmark");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Note)
				.HasMaxLength(50)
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

			builder.HasOne(x => x.Business)
				.WithMany(x => x.Bookmarks)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(x => x.Collection)
				.WithMany(x => x.Bookmarks)
				.HasForeignKey(x => x.CollectionId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
