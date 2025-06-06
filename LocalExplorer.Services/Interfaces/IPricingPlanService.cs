namespace LocalExplorer.Services.Interfaces
{
	public interface IPricingPlanService
	{
		Task<string> CreatePricingPlan(CreatePricingPlanRequest request);
		Task<List<GetPricingPlanRequest>> GetPricingPlanRequests();
		Task<List<GetPricingPlanRequest>> GetPricingPlanByRole();
	}
}
