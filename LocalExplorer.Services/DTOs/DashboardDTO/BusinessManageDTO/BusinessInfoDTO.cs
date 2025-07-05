using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.DashboardDTO.BusinessManageDTO
{
	public class BusinessInfoDTO
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string? Logo { get; set; }
		public int? FavoriteCount { get; set; }
		public TimeOnly OpenTime { get; set; }
		public TimeOnly CloseTime { get; set; }
		public string Location { get; set; }
		public string? PricingPlan { get; set; }
		public double? Cost { get; set; }
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public DateTimeOffset ExpiredTime { get; set; }
		public string Status { get; set; }
	}
}
