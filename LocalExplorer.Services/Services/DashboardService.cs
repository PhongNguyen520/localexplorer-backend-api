using LocalExplorer.Repositories.Entities;

namespace LocalExplorer.Services.Services
{
	public class DashboardService : IDashboardService
	{
		private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

		public DashboardService(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
            _userContextService = userContextService;
        }

		public async Task<BusinessDashboardResponse> GetBusinessDashboard()
		{
            var userId = _userContextService.GetUserId();

            var businesses = await _unitOfWork.GetRepository<Business>().Entities
									.Where(s => s.UserId == userId)
									.Include(s => s.Events)
									.Include(b => b.BusinessServices)
										.ThenInclude(bs => bs.ServiceType)
									.ToListAsync();

			var topBusiness = _mapper.Map<List<GetBusinessDashboardRequest>>(
								businesses
									.Where(s => s.Status != Status.Delete.ToString())
									.OrderByDescending(s => s.CreatedTime)
									.Take(2)
								);

			var response = new BusinessDashboardResponse
			{
				Business = businesses.Count(),
				Events = businesses.Sum(s => s.Events.Count),
				Favorites = businesses.Sum(s => s.FavoriteCount),
				Feedbacks = businesses.Sum(s => s.TotalFeedback),
				BusinessTop = topBusiness
			};

			return response;
		}
	}
}
