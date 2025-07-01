using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class GetUserManageRequest
	{
		public int PageIndex { get; set; } = 1;
		public int PageSize { get; set; } = 10;
		public string? Search { get; set; }
		public string? SortBy { get; set; }
		public bool IsAscending { get; set; } = true;
		public string? Role { get; set; }
		public string? Status { get; set; }
		public DateTimeOffset? CreatedFrom { get; set; }
		public DateTimeOffset? CreatedTo { get; set; }
		public DateTimeOffset? LastLoginFrom { get; set; }
		public DateTimeOffset? LastLoginTo { get; set; }
	}
}
