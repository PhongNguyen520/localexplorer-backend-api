using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using LocalExplorer.Services.DTOs.DashboardDTO.BusinessManageDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.ServiceManageDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class EventManageResponse
	{
		public StatsDTO Stats { get; set; }
		public BasePaginatedList<EventInfoDTO>? Events { get; set; }
	}
}
