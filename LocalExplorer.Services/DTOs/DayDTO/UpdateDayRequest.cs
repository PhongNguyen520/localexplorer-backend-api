using LocalExplorer.Services.DTOs.ActivityDTO;

namespace LocalExplorer.Services.DTOs.DayDTO
{
	public class UpdateDayRequest
	{
		public Guid Id { get; set; }
		public string Title { get; set; } = string.Empty;
		public string Note { get; set; } = string.Empty;
		public List<UpdateActivityRequest> Activities { get; set; }
	}
}
