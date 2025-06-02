namespace LocalExplorer.Services.DTOs.EventDTO
{
	public class GetEventResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Description { get; set; }
		public DateTime StartDate { get; set; }
		public DateTime EndDate { get; set; }
		public string Image { get; set; }
	}
}
