using LocalExplorer.Services.DTOs.BusinessServiceDTO;
using LocalExplorer.Services.DTOs.BusinessTypeDTO;
using LocalExplorer.Services.DTOs.EventDTO;
using LocalExplorer.Services.DTOs.FeedbackDTO;

namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessDetailResponse
	{
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string Description { get; set; }
		public string? Logo { get; set; }
		public string? Background { get; set; }
		public string? Website { get; set; }
		public List<string>? Hightlight { get; set; }
		public TimeOnly OpenTime { get; set; }
		public TimeOnly CloseTime { get; set; }
		public double? Cost { get; set; } = 0;
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
		public string Location { get; set; }
		public List<string> Images { get; set; }
		public List<GetEventResponse> Events { get; set; }
		public List<GetServiceResponse> Services { get; set; }
		public List<BusinessTypeResponse> Types { get; set; }
		public List<GetFeedbackResponse> Feedbacks { get; set; }
	}
}
