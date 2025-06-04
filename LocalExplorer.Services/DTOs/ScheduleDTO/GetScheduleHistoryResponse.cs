using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.ScheduleDTO
{
	public class GetScheduleHistoryResponse
	{
		public Guid Id { get; set; }
		public string CreatedTime { get; set; } = string.Empty;
		public string Name { get; set; } = string.Empty;
		public string Description { get; set; } = string.Empty;
		public string StartDate { get; set; } = string.Empty;
		public string EndDate { get; set; } = string.Empty;
		public double Budget { get; set; }
		public string Vehicle { get; set; } = string.Empty;
		public string Destination { get; set; } = string.Empty;
		public int MemberNumber { get; set; }
		public string Accommodation { get; set; } = string.Empty;
	}
}
