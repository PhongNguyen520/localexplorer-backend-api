namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessByLocationRequest
	{
		public string CountryName { get; set; }
		public string CountryCode { get; set; }
		public string? ProvinceName { get; set; }
		public string? ProvinceCode { get; set; }
		public string? DistrictName { get; set; }
		public string? DistrictCode { get; set; }
		public string? WardName { get; set; }
		public string? WardCode { get; set; }
	}
}
