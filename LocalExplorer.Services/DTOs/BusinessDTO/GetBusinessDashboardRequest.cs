namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessDashboardRequest
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string? Background { get; set; }
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public TimeOnly OpenTime { get; set; }
		public string Status { get; set; }
		public string Location { get; set; }
		public List<BusinessTypeResponse> Types { get; set; }
	}
}
