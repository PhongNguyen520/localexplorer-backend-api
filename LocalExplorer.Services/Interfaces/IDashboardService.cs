namespace LocalExplorer.Services.Interfaces
{
	public interface IDashboardService
	{
		Task<BusinessDashboardResponse> GetBusinessDashboard();
		Task<TravelerOverviewResponse> GetTravelerOverview();
		Task<AdminOverviewResponse> GetAdminOverview();
		Task<UserMangeResponse> GetUserManageData(GetUserManageRequest request);
		Task<BusinessManageResponse> GetBusinessManageData(GetBusinessManageRequest request);
		Task<EventManageResponse> GetEventManageData(GetEventManageRequest request);
		Task<TransactionManageResponse> GetTransactionManageData(GetTransactionManageRequest request);

	}
}
