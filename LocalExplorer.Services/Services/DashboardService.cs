using LocalExplorer.Repositories.Entities;
using LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO;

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

		public async Task<TravelerOverviewResponse> GetTravelerOverview()
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUserNotFound);

			var serviceTypes = await _unitOfWork.GetRepository<ServiceType>().Entities.Where(s => s.Status == "Active").Take(10).ToListAsync();

			var currentSchedule = await _unitOfWork
				.GetRepository<Schedule>().Entities
				.Where(sch => sch.UserId == Guid.Parse(userId) && sch.EndDate >= DateTime.Now)
				.OrderByDescending(sch => sch.StartDate <= DateTime.Now)
				.ThenBy(sch => sch.StartDate)
				.FirstOrDefaultAsync();

			var recommendBusiness = await _unitOfWork
				.GetRepository<Business>().Entities
				.Where(bus => bus.Status.Equals(BusinessStatus.Active.ToString()))
				.OrderByDescending(bus => bus.AvgRating)
				.ThenByDescending(bus => bus.FavoriteCount)
				.Take(5).ToListAsync();

			var events = await _unitOfWork
				.GetRepository<Event>().Entities
				.Where(eve => eve.EndDate >= DateTime.Now)
				.OrderByDescending(ev => ev.CreatedTime)
				.Take(5)
				.Include(e => e.Business).ToListAsync();

			var response = new TravelerOverviewResponse
			{
				serviceTypes = _mapper.Map<List<ServiceTypeResponse>>(serviceTypes),
				currentSchedule = currentSchedule != null ? _mapper.Map<ScheduleResponse>(currentSchedule) : null,
				recommendBusiness = _mapper.Map<List<BusinessResponse>>(recommendBusiness),

				events = events != null ? _mapper.Map<List<EventResponse>>(events) : new List<EventResponse>()
			};

			return response;
		}

	}
}
