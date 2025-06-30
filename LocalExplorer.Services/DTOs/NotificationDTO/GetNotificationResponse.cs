namespace LocalExplorer.Services.DTOs.NotificationDTO
{
	public class GetNotificationResponse
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public string CreateAt { get; set; }
		public bool IsRead { get; set; }
		public string RelateName { get; set; }
		public Guid RelateId { get; set; }
	}
}
