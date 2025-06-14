namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class UpdateBusinessProfileRequest
	{
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string Description { get; set; }
		public string? Website { get; set; }
		public List<string>? Hightlight { get; set; }
		public TimeOnly OpenTime { get; set; }
		public TimeOnly CloseTime { get; set; }
		public double? Cost { get; set; }
		public UpdateLocationRequest Location { get; set; }
	}
}
