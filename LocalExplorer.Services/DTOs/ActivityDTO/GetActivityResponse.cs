using LocalExplorer.Services.DTOs.BusinessDTO;

namespace LocalExplorer.Services.DTOs.ActivityDTO
{
	public class GetActivityResponse
	{
		public Guid Id { get; set; }
		public TimeOnly Timeline { get; set; }
		public string? Description { get; set; }
		public string? Note { get; set; }
		public Guid? BusinessId { get; set; }
		public GetActivityTypeResponse ActivityType { get; set; }
		public GetBusinessInActivityResponse? Business { get; set; }
	}
}
