using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO
{
	public class ChartDataDTO
	{
		public DateTimeOffset PaidAt { get; set; }
		public double Amount { get; set; }
	}
}
