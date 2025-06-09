namespace LocalExplorer.Services.Services
{
	public class DashboardService : IDashboardService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IMapper _mapper;

		public DashboardService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<BusinessDashboardResponse> GetBusinessDashboard()
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUserNotFound);

			var businesses = await _unitOfWork.GetRepository<Business>().Entities
									.Where(s => s.UserId == Guid.Parse(userId))
									.Include(s => s.Events)
									.ToListAsync();

			var response = new BusinessDashboardResponse
			{
				Business = businesses.Count(),
				Events = businesses.Sum(s => s.Events.Count),
				Favorites = businesses.Sum(s => s.FavoriteCount),
				Feedbacks = businesses.Sum(s => s.TotalFeedback)
			};

			return response;
		}
	}
}
