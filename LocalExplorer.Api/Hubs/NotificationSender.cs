using LocalExplorer.Core.Contracts;
using Microsoft.AspNetCore.SignalR;

namespace LocalExplorer.Api.Hubs
{
	public class NotificationSender : INotificationSender
	{
		private readonly IHubContext<NotificationHub> _hubContext;

		public NotificationSender(IHubContext<NotificationHub> hubContext)
		{
			_hubContext = hubContext;
		}

		public async Task SendNotificationToUserAsync(Guid userId, string message)
		{
			await _hubContext.Clients.User(userId.ToString())
				.SendAsync("ReceiveNotification", message);
		}
	}

}
