namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class BusinessServiceConfig : IEntityTypeConfiguration<BusinessService>
	{
		public void Configure(EntityTypeBuilder<BusinessService> builder)
		{
			builder.ToTable("BusinessService");

			builder.HasKey(x => x.Id);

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
				.WithMany(x => x.BusinessServices)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Cascade);

			builder.HasOne(x => x.ServiceType)
				.WithMany(x => x.BusinessServices)
				.HasForeignKey(x => x.ServiceTypeId)
				.OnDelete(DeleteBehavior.Cascade);
			#endregion
		}
	}
}
