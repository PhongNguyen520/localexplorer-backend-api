 namespace LocalExplorer.Repositories.Entities
{
	public class Feedback : BaseEntity
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public int Rating { get; set; }
		public string? Response { get; set; }
		public Status Status { get; set; }
		public Guid BusinessId { get; set; }
		public Guid UserId { get; set; }
		public virtual Business Business { get; set; }
		public virtual User User { get; set; }
		public virtual ICollection<FeedbackImage> Images { get; set; }
	}
}
