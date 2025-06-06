namespace LocalExplorer.Services.DTOs.FeedbackDTO
{
	public class GetFeedbackResponse
	{
		public Guid Id { get; set; }
		public string UserName { get; set; }
		public string UserAvatar { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public int Rating { get; set; }
		public List<string> Images { get; set; }
		public string? Response { get; set; }
	}
}
