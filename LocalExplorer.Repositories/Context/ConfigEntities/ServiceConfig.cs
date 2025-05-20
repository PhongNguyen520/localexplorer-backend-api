namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ServiceConfig : IEntityTypeConfiguration<Service>
	{
		public void Configure(EntityTypeBuilder<Service> builder)
		{
			builder.ToTable("Service");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(1000)
				.IsRequired();
			builder.Property(x => x.Price)
				.HasColumnType("decimal(10,2)")
				.IsRequired();
			builder.Property(x => x.Discount)
				.HasColumnType("decimal(3,2)")
				.IsRequired();
			builder.Property(x => x.Availability)
				.HasColumnType("bit")
				.IsRequired();
			builder.Property(x => x.Duration)
				.HasConversion(
					v => v.ToTimeSpan(),          // TimeOnly -> TimeSpan
					v => TimeOnly.FromTimeSpan(v) // TimeSpan -> TimeOnly
					)
				.HasColumnType("time")
				.IsRequired();
			builder.Property(x => x.Inclusions)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.Exclustions)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.Condition)
				.HasMaxLength(255)
				.IsRequired(false);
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
				.WithMany(x => x.Services)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
