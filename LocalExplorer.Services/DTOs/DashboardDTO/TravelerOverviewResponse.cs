using LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class TravelerOverviewResponse
	{
		public List<ServiceTypeResponse> serviceTypes { get; set; } = new List<ServiceTypeResponse>();
		public ScheduleResponse? currentSchedule { get; set; }
		public List<BusinessResponse> recommendBusiness { get; set; } = new List<BusinessResponse>();
		public List<EventResponse>? events { get; set; } = new List<EventResponse>();
	}
}
