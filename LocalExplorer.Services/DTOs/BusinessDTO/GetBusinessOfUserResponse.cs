using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessOfUserResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string? Background { get; set; }
		public int? FavoriteCount { get; set; } = 0;
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public string Status { get; set; }
		public string Location { get; set; }
		public string PricingPlan { get; set; }
		public string ExpiredTime { get; set; }
	}
}
