using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO
{
	public class TopBusinessDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Logo { get; set; }
		public string Background { get; set; }
		public decimal AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public string Location { get; set; }
	}
}
