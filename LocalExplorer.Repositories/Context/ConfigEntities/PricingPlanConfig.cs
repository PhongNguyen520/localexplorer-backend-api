namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class PricingPlanConfig : IEntityTypeConfiguration<PricingPlan>
	{
		public void Configure(EntityTypeBuilder<PricingPlan> builder)
		{
			builder.ToTable("PricingPlan");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Level)
				.HasMaxLength(50)
				.IsRequired();
			builder.Property(x => x.Fee)
				.HasColumnType("decimal(10,2)")
				.IsRequired();
			builder.Property(x => x.Features)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.Target)
				.HasMaxLength(20)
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
			builder.HasMany(u => u.Businesses)
				.WithOne(t => t.PricingPlan)
				.HasForeignKey(t => t.PricingPlanId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
