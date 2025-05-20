 namespace LocalExplorer.Repositories.Entities
{
	public class Notification : BaseEntity
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public bool IsRead { get; set; }
		public string Status { get; set; }
		public string RelateName { get; set; }
		public Guid RelateId { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
	}
}
