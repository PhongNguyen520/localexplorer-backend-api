namespace LocalExplorer.Services.DTOs.NotificationDTO
{
	public class CreateNotificationRequest
	{
		public string Title { get; set; }
		public string Content { get; set; }
		public string RelateName { get; set; }
		public Guid RelateId { get; set; }
		public Guid UserId { get; set; }
	}
}
