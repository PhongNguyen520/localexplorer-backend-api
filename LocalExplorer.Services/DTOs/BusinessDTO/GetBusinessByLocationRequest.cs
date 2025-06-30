namespace LocalExplorer.Services.DTOs.BusinessDTO
{
	public class GetBusinessByLocationRequest
	{
		public string SearchTerm { get; set; } = string.Empty;
		public string SearchName { get; set; } = string.Empty;
		public SortByEnum SortBy { get; set; }
		public double MinCost { get; set; } = 10000;
		public double MaxCost { get; set; } = 1000000;
		public Guid? ServiceTypeId { get; set; }
		public int? PageIndex { get; set; } = 1;
		public int? PageSize { get; set; } = 10;
	}
}
