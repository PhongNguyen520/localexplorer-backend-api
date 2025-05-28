namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessByLocationRequest
	{
		public string CountryName { get; set; }
		public string? ProvinceName { get; set; }
		public string? DistrictName { get; set; }
		public string? WardName { get; set; }
		public SortByEnum SortBy { get; set; }
		public int? PageIndex { get; set; } = 1;
		public int? PageSize { get; set; } = 10;
	}
}
