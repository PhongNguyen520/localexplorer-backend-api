using Microsoft.EntityFrameworkCore;

namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class LocationConfig : IEntityTypeConfiguration<Location>
	{
		public void Configure(EntityTypeBuilder<Location> builder)
		{
			builder.ToTable("Location");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.CountryName)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.CountryCode)
				.HasMaxLength(20)
				.IsRequired();
			builder.Property(x => x.ProvinceName)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.ProvinceCode)
				.HasMaxLength(20)
				.IsRequired();
			builder.Property(x => x.DistrictName)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.DistrictCode)
				.HasMaxLength(20)
				.IsRequired(); 
			builder.Property(x => x.WardName)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.WardCode)
				.HasMaxLength(20)
				.IsRequired(); 
			builder.Property(x => x.AddressDetail)
				.HasMaxLength(100)
				.IsRequired();
			builder.Property(x => x.Latitude)
				.HasColumnType("decimal(9,6)");
			builder.Property(x => x.Longitude)
				.HasColumnType("decimal(9,6)");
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
				.WithOne(x => x.Location)
				.HasForeignKey<Location>(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
