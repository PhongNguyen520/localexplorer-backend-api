using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace LocalExplorer.Api.Hubs
{
	[Authorize]
	public class NotificationHub : Hub
	{	
	}
}
