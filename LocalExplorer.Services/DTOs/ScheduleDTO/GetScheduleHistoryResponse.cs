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
		public DateTimeOffset CreatedTime { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public double Budget { get; set; }
		public string Vehicle { get; set; }
		public string Destination { get; set; }
		public int MemberNumber { get; set; }
		public string Accommodation { get; set; }
	}
}
