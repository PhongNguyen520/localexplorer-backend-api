using LocalExplorer.Core.Enums.PricingPlan;
using LocalExplorer.Services.DTOs.PricingPlanDTO;

namespace LocalExplorer.Services.Services
{
	public class PricingPlanService : IPricingPlanService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public PricingPlanService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
		}
		public async Task<string> CreatePricingPlan(CreatePricingPlanRequest request)
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var result = _mapper.Map<PricingPlan>(request);
				result.Status = Status.Active.ToString();
				await _unitOfWork.GetRepository<PricingPlan>().InsertAsync(result);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return "Successful";
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<List<GetPricingPlanRequest>> GetPricingPlanByRole()
		{
			var role = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.Role)?.Value;
			if (Enum.TryParse(role, out PricingPlanType planType))
			{
				return await GetPricingPlansByTarget(planType);
			}

			throw new UnauthorizedAccessException(ErrorMessages.ErrorMessageNoPermission);
		}

		private async Task<List<GetPricingPlanRequest>> GetPricingPlansByTarget(PricingPlanType planType)
		{
			var plans = await _unitOfWork.GetRepository<PricingPlan>()
				.SearchAsync(x => x.Target == planType.ToString());

			var map = _mapper.Map<List<GetPricingPlanRequest>>(plans);
			var result = map.OrderBy(x => x.Level);

			return plans.Any() ? result.ToList() : new List<GetPricingPlanRequest>();
		}

		public async Task<List<GetPricingPlanRequest>> GetPricingPlanRequests()
		{
			var plans = await _unitOfWork.GetRepository<PricingPlan>().GetAllAsync();
			
			return _mapper.Map<List<GetPricingPlanRequest>>(plans);
		}

	}
}
