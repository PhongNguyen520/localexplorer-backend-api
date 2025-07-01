using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class GetEventManageRequest
	{
		public string? Search { get; set; }
		public int PageIndex { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public string? Status { get; set; }
		public DateTimeOffset? StartDate { get; set; }
		public DateTimeOffset? EndDate { get; set; }
	}
}
