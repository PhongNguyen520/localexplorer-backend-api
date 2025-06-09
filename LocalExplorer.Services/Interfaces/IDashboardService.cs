namespace LocalExplorer.Services.Interfaces
{
	public interface IDashboardService
	{
		Task<BusinessDashboardResponse> GetBusinessDashboard();
	}
}
