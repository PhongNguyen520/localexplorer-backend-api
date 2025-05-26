using LocalExplorer.Services.DTOs.PricingPlanDTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalExplorer.Services.Interfaces
{
	public interface IPricingPlanService
	{
		Task<string> CreatePricingPlan(CreatePricingPlanRequest request);
		Task<List<GetPricingPlanRequest>> GetPricingPlanRequests();
		Task<List<GetPricingPlanRequest>> GetPricingPlanByRole();
	}
}
