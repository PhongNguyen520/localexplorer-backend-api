 namespace LocalExplorer.Repositories.Entities
{
	public class FeedbackImage : BaseEntity
	{
		public string ImageUrl { get; set; }
		public string Status { get; set; }
		public Guid FeedbackId { get; set; }
		public virtual Feedback Feedback { get; set; }
	}
}
