using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class ReportConfig : IEntityTypeConfiguration<Report>
	{
		public void Configure(EntityTypeBuilder<Report> builder)
		{
			builder.ToTable("Report");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Reason)
				.HasMaxLength(255)
				.IsRequired();

			builder.Property(x => x.AdminNote)
				.HasMaxLength(100)
				.IsRequired(false);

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

			builder.HasOne(x => x.User)
				.WithMany(x => x.Reports)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);

			builder.HasOne(x => x.Business)
				.WithMany(x => x.Reports)
				.HasForeignKey(x => x.BusinessId)
				.OnDelete(DeleteBehavior.Restrict);
		}
	}
}
