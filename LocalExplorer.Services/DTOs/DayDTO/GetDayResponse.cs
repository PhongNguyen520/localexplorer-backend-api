using LocalExplorer.Services.DTOs.ActivityDTO;

namespace LocalExplorer.Services.DTOs.DayDTO
{
	public class GetDayResponse
	{
		public Guid Id { get; set; }
		public string Title { get; set; }
		public string DateTime { get; set; }
		public int DayNumber { get; set; }
		public string? Note { get; set; }
		public List<GetActivityResponse> Activities { get; set; }
	}
}
