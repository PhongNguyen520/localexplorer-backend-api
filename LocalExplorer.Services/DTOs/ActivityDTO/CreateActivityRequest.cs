namespace LocalExplorer.Services.DTOs.ActivityDTO
{
	public class CreateActivityRequest
	{
		public TimeOnly Timeline { get; set; }
		public string? Description { get; set; }
		public double? Cost { get; set; }
		public string? Note { get; set; }
		public Guid? BusinessId { get; set; }
		public Guid ActivityTypeId { get; set; }
	}
}
