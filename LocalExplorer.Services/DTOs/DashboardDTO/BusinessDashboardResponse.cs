namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class BusinessDashboardResponse
	{
		public int Business { get; set; } = 0;
		public int? Favorites { get; set; } = 0;
		public int Feedbacks { get; set; } = 0;
		public int Events { get; set; } = 0;
		public List<GetBusinessDashboardRequest> BusinessTop { get; set; }
	}
}
