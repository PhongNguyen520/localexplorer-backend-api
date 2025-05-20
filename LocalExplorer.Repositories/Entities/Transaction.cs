 namespace LocalExplorer.Repositories.Entities
{
	public class Transaction : BaseEntity
	{
		public double Fee { get; set; }
		public string Description { get; set; }
		public string Type { get; set; }
		public string Method { get; set; }
		public string Status { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
	}
}
