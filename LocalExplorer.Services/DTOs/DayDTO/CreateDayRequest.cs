using LocalExplorer.Services.DTOs.ActivityDTO;

namespace LocalExplorer.Services.DTOs.DayDTO
{
	public class CreateDayRequest
	{
		public string Title { get; set; } = string.Empty;
		public DateTime DateTime { get; set; }
		public int DayNumber { get; set; }
		public string? Note { get; set; }
		public List<CreateActivityRequest>? Activities { get; set; }
	}
}
