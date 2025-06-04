using LocalExplorer.Services.DTOs.LocationDTO;

namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class CreateBusinessRequest
	{
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string Description { get; set; }
		public string? Website { get; set; }
		public List<string>? Hightlight { get; set; }
		public TimeOnly OpenTime { get; set; }
		public TimeOnly CloseTime { get; set; }
		public double Cost { get; set; } = 0;
		public Guid PricingPlanId { get; set; }
		public List<Guid> Services { get; set; }
		public CreateLocationRequest Location { get; set; }
	}
}
