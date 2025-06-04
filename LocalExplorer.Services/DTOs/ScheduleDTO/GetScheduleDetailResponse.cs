using LocalExplorer.Services.DTOs.DayDTO;

namespace LocalExplorer.Services.DTOs.ScheduleDTO
{
	public class GetScheduleDetailResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public string StartDate { get; set; }
		public string EndDate { get; set; }
		public double Budget { get; set; }
		public string Vehicle { get; set; }
		public string Destination { get; set; }
		public int MemberNumber { get; set; }
		public string Accommodation { get; set; }
		public List<GetDayResponse> Days { get; set; }
	}
}
