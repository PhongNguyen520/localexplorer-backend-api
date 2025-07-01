using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO
{
	public class NotificationsDTO
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public string Content { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
		public string UserName { get; set; }
		public string Avatar { get; set; }
	}
}
