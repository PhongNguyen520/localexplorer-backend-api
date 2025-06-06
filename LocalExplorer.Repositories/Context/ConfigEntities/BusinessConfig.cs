namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class BusinessConfig : IEntityTypeConfiguration<Business>
	{
		public void Configure(EntityTypeBuilder<Business> builder)
		{
			builder.ToTable("Business");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Name)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Introduction)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(1000)
				.IsRequired();
			builder.Property(x => x.Logo)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.Background)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.Website)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.Hightlight)
				.HasMaxLength(255)
				.IsRequired(false);
			builder.Property(x => x.OpenTime)
				.HasConversion(
					v => v.ToTimeSpan(),          // TimeOnly -> TimeSpan
					v => TimeOnly.FromTimeSpan(v) // TimeSpan -> TimeOnly
					)
				.HasColumnType("time")
				.IsRequired();
			builder.Property(x => x.CloseTime)
				.HasConversion(
					v => v.ToTimeSpan(),          // TimeOnly -> TimeSpan
					v => TimeOnly.FromTimeSpan(v) // TimeSpan -> TimeOnly
					)
				.HasColumnType("time")
				.IsRequired();
			builder.Property(x => x.FavoriteCount)
				.HasColumnType("int")
				.IsRequired(false);
			builder.Property(x => x.Cost)
				.HasColumnType("decimal(18,2)")
				.IsRequired(false);
			builder.Property(x => x.AvgRating)
				.HasColumnType("decimal(3,2)")
				.IsRequired();
			builder.Property(x => x.TotalFeedback)
				.HasColumnType("int")
				.IsRequired();
			builder.Property(x => x.ExpiredTime)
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
				.WithMany(x => x.Businesses)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(x => x.PricingPlan)
				.WithMany(x => x.Businesses)
				.HasForeignKey(x => x.PricingPlanId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(b => b.Location)
				.WithOne(l => l.Business)
				.HasForeignKey<Location>(l => l.BusinessId);

			builder.HasMany(x => x.Images)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.BusinessServices)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Events)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Services)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Feedbacks)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasMany(x => x.Bookmarks)
				.WithOne(x => x.Business)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
