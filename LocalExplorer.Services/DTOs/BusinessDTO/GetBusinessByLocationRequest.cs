namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessByLocationRequest
	{
		public string SearchTerm { get; set; } = string.Empty;
		public SortByEnum SortBy { get; set; }
		public int? PageIndex { get; set; } = 1;
		public int? PageSize { get; set; } = 10;
	}
}
