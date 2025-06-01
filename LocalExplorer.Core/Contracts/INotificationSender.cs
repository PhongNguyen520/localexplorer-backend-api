using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Core.Contracts
{
	public interface INotificationSender
	{
		Task SendNotificationToUserAsync(Guid userId, string message);
	}
}
