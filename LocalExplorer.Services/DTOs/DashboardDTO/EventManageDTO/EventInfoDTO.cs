using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.ServiceManageDTO
{
	public class EventInfoDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Image { get; set; }
		public string Status { get; set; }
		public string BusinessName { get; set; }
		public string BusinessLogo { get; set; }
		public DateTimeOffset CreatedTime { get; set; }
	}
}
