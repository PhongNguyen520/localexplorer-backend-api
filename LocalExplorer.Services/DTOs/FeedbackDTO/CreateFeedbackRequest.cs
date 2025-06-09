namespace LocalExplorer.Services.DTOs.FeedbackDTO
{
	public class CreateFeedbackRequest
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public int Rating { get; set; }
		public Guid BusinessId { get; set; }
		public List<IFormFile>? Images { get; set; }
	}
}
