namespace LocalExplorer.Services.DTOs.FeedbackDTO
{
	public class UpdateRelyFeedbackRequest
	{
		public Guid Id { get; set; }
		public string Response { get; set; } = string.Empty;
	}
}
