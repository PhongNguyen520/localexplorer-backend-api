using LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
    public class AdminOverviewResponse
    {
		public StatsDTO? Stats { get; set; }
		public List<ChartDataDTO>? Charts { get; set; }
		public List<TopBusinessDTO>? TopBusinesses { get; set; }
		public List<NotificationsDTO>? Notifications { get; set; }
	}
}
