namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ServiceTypeConfig : IEntityTypeConfiguration<ServiceType>
	{
		public void Configure(EntityTypeBuilder<ServiceType> builder)
		{
			builder.ToTable("ServiceType");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Icon)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(1000)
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
			builder.HasMany(x => x.BusinessServices)
				.WithOne(x => x.ServiceType)
				.HasForeignKey(x => x.ServiceTypeId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
