namespace LocalExplorer.Repositories.Context.ConfigEntities
{
	public class TransactionConfig : IEntityTypeConfiguration<Transaction>
	{
		public void Configure(EntityTypeBuilder<Transaction> builder)
		{
			builder.ToTable("Transaction");

			builder.HasKey(x => x.Id);

			builder.Property(x => x.Fee)
				.HasColumnType("decimal(10,2)")
				.IsRequired();
			builder.Property(x => x.Description)
				.HasMaxLength(255)
				.IsRequired();
			builder.Property(x => x.Type)
				.HasMaxLength(10)
				.IsRequired();
			builder.Property(x => x.Method)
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
			builder.HasOne(x => x.User)
				.WithMany(x => x.Transactions)
				.HasForeignKey(x => x.UserId)
				.OnDelete(DeleteBehavior.Restrict);
			#endregion
		}
	}
}
