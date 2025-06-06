namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessInActivityResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Introduction { get; set; }
		public string? Background { get; set; }
		public double? Cost { get; set; } = 0;
		public int? FavoriteCount { get; set; } = 0;
		public float AvgRating { get; set; }
		public int TotalFeedback { get; set; }
	}
}
