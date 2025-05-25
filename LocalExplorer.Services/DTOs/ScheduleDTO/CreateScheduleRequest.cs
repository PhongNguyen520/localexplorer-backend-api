using LocalExplorer.Services.DTOs.DayDTO;

namespace LocalExplorer.Services.DTOs.ScheduleDTO
{
	public class CreateScheduleRequest
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public double Budget { get; set; }
		public string Vehicle { get; set; }
		public string Destination { get; set; }
		public int MemberNumber { get; set; }
		public string Accommodation { get; set; }
		public List<CreateDayRequest> Days { get; set; }
	}
}
