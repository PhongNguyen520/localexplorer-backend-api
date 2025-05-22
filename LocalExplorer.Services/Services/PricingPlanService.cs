using LocalExplorer.Services.DTOs.PricingPlanDTO;

namespace LocalExplorer.Services.Services
{
	public class PricingPlanService : IPricingPlanService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;

		public PricingPlanService(IUnitOfWork unitOfWork, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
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

		public async Task<List<GetPricingPlanRequest>> GetPricingPlanRequests()
		{
			var plans = await _unitOfWork.GetRepository<PricingPlan>().GetAllAsync();
			
			return _mapper.Map<List<GetPricingPlanRequest>>(plans);
		}
	}
}
