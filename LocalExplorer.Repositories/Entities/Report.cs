namespace LocalExplorer.Repositories.Entities
{
	public class Report : BaseEntity
	{
		public string Reason { get; set; }
		public string? AdminNote { get; set; }
		public Status Status { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
		public Guid BusinessId { get; set; }
		public virtual Business Business { get; set; }
	}
}
