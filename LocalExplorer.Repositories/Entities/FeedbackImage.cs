 namespace LocalExplorer.Repositories.Entities
{
	public class FeedbackImage : BaseEntity
	{
		public string ImageUrl { get; set; }
		public Status Status { get; set; }
		public Guid FeedbackId { get; set; }
		public virtual Feedback Feedback { get; set; }
	}
}
