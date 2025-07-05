using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class GetBusinessManageRequest
	{
		public string? Search { get; set; }
		public int PageIndex { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public string? SortBy { get; set; }
		public bool IsDescending { get; set; } = false;
		public string? FilterBy { get; set; }
		public string? FilterValue { get; set; }
		public string? Status { get; set; }
		public DateTimeOffset? StartDate { get; set; }
		public DateTimeOffset? EndDate { get; set; }
	}
}
