using LocalExplorer.Services.DTOs.NotificationDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface INotificationService
	{
		Task<string> SendExpiringSoonNotifications();
		Task<string> SendScheduleStartNotifications();
		Task<BasePaginatedList<GetNotificationResponse>> GetListNotification(int index, int pageSize);
		Task<GetNotificationResponse> GetNotificationDetail(Guid id);
		Task<string> DeleteNotification(Guid id);
	}
}
