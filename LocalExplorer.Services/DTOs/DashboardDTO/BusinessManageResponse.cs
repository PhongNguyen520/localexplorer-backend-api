using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using LocalExplorer.Services.DTOs.DashboardDTO.BusinessManageDTO;

namespace LocalExplorer.Services.DTOs.DashboardDTO
{
	public class BusinessManageResponse
	{
		public StatsDTO Stats { get; set; }
		public BasePaginatedList<BusinessInfoDTO>? Businesses { get; set; }
	}
}
