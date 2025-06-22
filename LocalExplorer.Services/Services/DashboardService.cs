using LocalExplorer.Repositories.Entities;
using LocalExplorer.Services.DTOs.DashboardDTO.AdminOverviewDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.Base;
using LocalExplorer.Services.DTOs.DashboardDTO.BusinessManageDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.ServiceManageDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.TransactionDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.TravelerOverviewDTO;
using LocalExplorer.Services.DTOs.DashboardDTO.UserManageDTO;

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


		public async Task<AdminOverviewResponse> GetAdminOverview()
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUserNotFound);

			var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

			var travelerRoleId = await GetTravelerRoleIdAsync(RoleEnum.Traveler.ToString());

			var travelerUsers = await GetTravelerUsersAsync(travelerRoleId);

			var businesses = await _unitOfWork.GetRepository<Business>().Entities.Include(b => b.Location).ToListAsync();

			var users = await _unitOfWork.GetRepository<User>().Entities.ToListAsync();

			var transactions = await _unitOfWork.GetRepository<Transaction>().Entities.Where(t => t.Status == PaymentStatus.Completed.ToString()).ToListAsync();

			var notifications = await _unitOfWork.GetRepository<Notification>().Entities.Where(n => n.UserId == Guid.Parse(userId))
		   .Include(n => n.User)
		   .OrderByDescending(n => n.CreatedTime)
		   .Take(5)
		   .ToListAsync();

			var previousTransactions = await _unitOfWork.GetRepository<Transaction>().Entities
				.Where(t => t.CreatedTime >= thirtyDaysAgo && t.Status == PaymentStatus.Completed.ToString())
				.ToListAsync();

			var previousCounts = await GetPreviousCountsAsync(thirtyDaysAgo, travelerRoleId);

			var currentRevenue = transactions.Sum(t => t.Amount);

			var stats = CalculateAllStats(
				businesses.Count, users.Count, currentRevenue, travelerUsers.Count,
				previousCounts.Business, previousCounts.User, previousCounts.Revenue, previousCounts.Traveler
			);

			return new AdminOverviewResponse
			{
				Stats = stats,
				Charts = _mapper.Map<List<ChartDataDTO>>(transactions),
				TopBusinesses = businesses
							   .OrderByDescending(b => b.FavoriteCount)
							   .Take(5)
							   .Select(b => _mapper.Map<TopBusinessDTO>(b))
							   .ToList(),
				Notifications = _mapper.Map<List<NotificationsDTO>>(notifications)
			};
		}

		private async Task<Guid> GetTravelerRoleIdAsync(string roleName)
		{
			return await _unitOfWork.GetRepository<IdentityRole<Guid>>()
				.Entities
				.Where(r => r.Name == roleName)
				.Select(r => r.Id)
				.FirstOrDefaultAsync();
		}

		private async Task<(int Business, int User, double Revenue, int Traveler)> GetPreviousCountsAsync(
	DateTime thirtyDaysAgo, Guid travelerRoleId)
		{
			var sevenDaysAgo = DateTime.UtcNow.AddDays(-7);

			var previousBusinessCount = await _unitOfWork.GetRepository<Business>()
				.Entities
				.CountAsync(b => b.CreatedTime < thirtyDaysAgo);

			var previousUserCount = await _unitOfWork.GetRepository<User>()
				.Entities
				.CountAsync(u => u.CreatedTime < thirtyDaysAgo);

			var previousRevenue = await _unitOfWork.GetRepository<Transaction>()
				.Entities
				.Where(t => t.Status == PaymentStatus.Completed.ToString() && t.CreatedTime < thirtyDaysAgo)
				.SumAsync(t => t.Amount);

			var previousTravelerCount = await _unitOfWork.GetRepository<User>()
				.Entities
				.Join(_unitOfWork.GetRepository<IdentityUserRole<Guid>>().Entities,
					u => u.Id,
					ur => ur.UserId,
					(u, ur) => new { User = u, UserRole = ur })
				.Where(x => x.UserRole.RoleId == travelerRoleId && x.User.CreatedTime < sevenDaysAgo)
				.CountAsync();

			return (previousBusinessCount, previousUserCount, previousRevenue, previousTravelerCount);
		}

		private async Task<List<User>> GetTravelerUsersAsync(Guid travelerRoleId)
		{
			return await _unitOfWork.GetRepository<User>()
				.Entities
				.Join(_unitOfWork.GetRepository<IdentityUserRole<Guid>>().Entities,
					u => u.Id,
					ur => ur.UserId,
					(u, ur) => new { User = u, UserRole = ur })
				.Where(x => x.UserRole.RoleId == travelerRoleId)
				.Select(x => x.User)
				.ToListAsync();
		}

		private StatsDTO CalculateAllStats(
	int businessCount, int userCount, double currentRevenue, int travelerCount,
	int previousBusinessCount, int previousUserCount, double previousRevenue, int previousTravelerCount)
		{
			var (businessChange, businessTrend, businessDiff) = CalculateStats(businessCount, previousBusinessCount);
			var (userChange, userTrend, userDiff) = CalculateStats(userCount, previousUserCount);
			var (revenueChange, revenueTrend, revenueDiff) = CalculateRevenueStats(currentRevenue, previousRevenue);
			var (downloadsChange, downloadsTrend, downloadsDiff) = CalculateStats(travelerCount, previousTravelerCount);

			return new StatsDTO
			{
				CartOne = new StatItemDTO
				{
					Value = businessCount,
					Change = businessChange,
					Trend = businessTrend,
					Difference = businessDiff
				},
				CartTwo = new StatItemDTO
				{
					Value = userCount,
					Change = userChange,
					Trend = userTrend,
					Difference = userDiff
				},
				CartThree = new StatItemDTO
				{
					Value = (int)currentRevenue,
					Change = revenueChange,
					Trend = revenueTrend,
					Difference = (int)revenueDiff
				},
				CartFour = new StatItemDTO
				{
					Value = travelerCount,
					Change = downloadsChange,
					Trend = downloadsTrend,
					Difference = downloadsDiff
				}
			};
		}

		private (string change, string trend, double difference) CalculateRevenueStats(double currentRevenue, double previousRevenue)
		{
			if (previousRevenue == 0)
			{
				return currentRevenue == 0
					? ("0%", "neutral", 0)
					: ("+100%", "up", currentRevenue);
			}

			var difference = currentRevenue - previousRevenue;
			var percentageChange = (difference / previousRevenue) * 100;
			var trend = difference > 0 ? "up" : difference < 0 ? "down" : "neutral";

			var change = $"{(percentageChange >= 0 ? "+" : "")}{percentageChange:0.0}%";

			return (change, trend, Math.Abs(difference));
		}

		private (string change, string trend, int difference) CalculateStats(int currentCount, int previousCount)
		{
			if (previousCount == 0)
			{
				return currentCount == 0
					? ("0%", "neutral", 0)
					: ("+100%", "up", currentCount);
			}

			var difference = currentCount - previousCount;
			var percentageChange = (difference / (double)previousCount) * 100;
			var trend = percentageChange > 100 ? "up" : percentageChange < 100 ? "down" : "neutral";

			var change = $"{(percentageChange >= 100 ? "+" : "")}{percentageChange - 100:0.0}%";

			return (change, trend, Math.Abs(difference));
		}

		public async Task<UserMangeResponse> GetUserManageData(GetUserManageRequest request)
		{
			var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

			var baseQuery = _unitOfWork.GetRepository<User>().Entities.AsQueryable();

			if (!string.IsNullOrEmpty(request.Search))
				baseQuery = baseQuery.Where(u =>
					u.UserName.Contains(request.Search) ||
					u.Email.Contains(request.Search));

			if (!string.IsNullOrEmpty(request.Status))
				baseQuery = baseQuery.Where(u => u.Status == request.Status);

			var total = await baseQuery.CountAsync();
			var active = await baseQuery.CountAsync(u => u.Status == UserStatus.Active.ToString());
			var banned = await baseQuery.CountAsync(u => u.Status == UserStatus.Banned.ToString());
			var pending = await baseQuery.CountAsync(u => u.Status == UserStatus.Pending.ToString());
			var previousCounts = await GetPreviousUserCountsAsync(thirtyDaysAgo);


			IOrderedQueryable<User> orderedQuery;
			if (string.IsNullOrEmpty(request.SortBy))
			{
				orderedQuery = request.IsAscending
					? baseQuery.OrderBy(u => u.CreatedTime)
					: baseQuery.OrderByDescending(u => u.CreatedTime);
			}
			else
			{
				orderedQuery = request.IsAscending
					? baseQuery.OrderBy(u => EF.Property<object>(u, request.SortBy))
					: baseQuery.OrderByDescending(u => EF.Property<object>(u, request.SortBy));
			}

			var pagedUsers = await orderedQuery
				.Skip((request.PageIndex - 1) * request.PageSize)
				.Take(request.PageSize)
				.ToListAsync();


			return new UserMangeResponse
			{
				Stats = new StatsDTO
				{
					CartOne = CalculateStatItem(total, previousCounts.TotalUser),
					CartTwo = CalculateStatItem(active, previousCounts.ActiveUser),
					CartThree = CalculateStatItem(banned, previousCounts.BannedUser),
					CartFour = CalculateStatItem(pending, previousCounts.PendingUser)
				},
				Users = new BasePaginatedList<UserInfoDTO>(
					_mapper.Map<List<UserInfoDTO>>(pagedUsers),
					total,
					request.PageIndex,
					request.PageSize)
			};
		}

		private async Task<(int TotalUser, int ActiveUser, int BannedUser, int PendingUser)>
			GetPreviousUserCountsAsync(DateTime thirtyDaysAgo)
		{
			var previousTotal = await _unitOfWork.GetRepository<User>()
				.Entities
				.CountAsync(u => u.CreatedTime < thirtyDaysAgo);

			var previousActive = await _unitOfWork.GetRepository<User>()
				.Entities
				.CountAsync(u => u.Status == UserStatus.Active.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousBanned = await _unitOfWork.GetRepository<User>()
				.Entities
				.CountAsync(u => u.Status == UserStatus.Banned.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousPending = await _unitOfWork.GetRepository<User>()
				.Entities
				.CountAsync(u => u.Status == UserStatus.Pending.ToString() && u.CreatedTime < thirtyDaysAgo);



			return (previousTotal, previousActive, previousBanned, previousPending);
		}

		private StatItemDTO CalculateStatItem(int currentCount, int previousCount)
		{
			var (change, trend, difference) = CalculateStats(currentCount, previousCount);

			return new StatItemDTO
			{
				Value = currentCount,
				Change = change,
				Trend = trend,
				Difference = difference
			};
		}


		public async Task<BusinessManageResponse> GetBusinessManageData(GetBusinessManageRequest request)
		{

			var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

			var baseQuery = _unitOfWork.GetRepository<Business>().Entities.Include(b => b.PricingPlan).Include(b => b.Location).AsQueryable();

			if (!string.IsNullOrEmpty(request.Search))
				baseQuery = baseQuery.Where(b =>
									b.Name.Contains(request.Search) ||
														b.Description.Contains(request.Search));

			if (!string.IsNullOrEmpty(request.Status))
				baseQuery = baseQuery.Where(b => b.Status == request.Status);
			var total = baseQuery.Count();
			var active = baseQuery.Count(b => b.Status == BusinessStatus.Active.ToString());
			var stop = baseQuery.Count(b => b.Status == BusinessStatus.Stop.ToString());
			var pending = baseQuery.Count(b => b.Status == BusinessStatus.Pending.ToString());
			var previousCounts = await GetPreviousBusinessCountsAsync(thirtyDaysAgo);


			IOrderedQueryable<Business> orderedQuery;
			if (string.IsNullOrEmpty(request.SortBy))
			{
				orderedQuery = request.IsDescending
					? baseQuery.OrderByDescending(u => u.CreatedTime)
					: baseQuery.OrderBy(u => u.CreatedTime);
			}
			else
			{
				orderedQuery = request.IsDescending
					? baseQuery.OrderByDescending(u => EF.Property<object>(u, request.SortBy))
					: baseQuery.OrderBy(u => EF.Property<object>(u, request.SortBy));
			}

			var pagedBusinesses = await orderedQuery
				.Skip((request.PageIndex - 1) * request.PageSize)
				.Take(request.PageSize)
				.ToListAsync();


			return new BusinessManageResponse
			{
				Stats = new StatsDTO
				{
					CartOne = CalculateStatItem(total, previousCounts.TotalBusiness),
					CartTwo = CalculateStatItem(active, previousCounts.ActiveBusiness),
					CartThree = CalculateStatItem(stop, previousCounts.PendingBusiness),
					CartFour = CalculateStatItem(pending, previousCounts.StopBusiness)
				},
				Businesses = new BasePaginatedList<BusinessInfoDTO>(
					_mapper.Map<List<BusinessInfoDTO>>(pagedBusinesses),
					total,
					request.PageIndex,
					request.PageSize)
			};
		}
		private async Task<(int TotalBusiness, int ActiveBusiness, int StopBusiness, int PendingBusiness)>
		GetPreviousBusinessCountsAsync(DateTime thirtyDaysAgo)
		{
			var previousTotal = await _unitOfWork.GetRepository<Business>()
				.Entities
				.CountAsync(u => u.CreatedTime < thirtyDaysAgo);

			var previousActive = await _unitOfWork.GetRepository<Business>()
				.Entities
				.CountAsync(u => u.Status == BusinessStatus.Active.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousStop = await _unitOfWork.GetRepository<Business>()
				.Entities
				.CountAsync(u => u.Status == BusinessStatus.Stop.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousPending = await _unitOfWork.GetRepository<Business>()
				.Entities
				.CountAsync(u => u.Status == BusinessStatus.Pending.ToString() && u.CreatedTime < thirtyDaysAgo);

			return (previousTotal, previousActive, previousStop, previousPending);
		}

		public async Task<EventManageResponse> GetEventManageData(GetEventManageRequest request)
		{

			var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

			var baseQuery = _unitOfWork.GetRepository<Event>().Entities.Include(b => b.Business).AsQueryable();

			if (!string.IsNullOrEmpty(request.Search))
				baseQuery = baseQuery.Where(b =>
									b.Name.Contains(request.Search) ||
														b.Description.Contains(request.Search));

			if (!string.IsNullOrEmpty(request.Status))
				baseQuery = baseQuery.Where(b => b.Status == request.Status);
			var total = baseQuery.Count();
			var active = baseQuery.Count(b => b.Status == Status.Active.ToString());
			var stop = baseQuery.Count(b => b.Status == Status.Delete.ToString());
			var pending = baseQuery.Count(b => b.Status == Status.InActive.ToString());
			var previousCounts = await GetPreviousEventCountsAsync(thirtyDaysAgo);

			var pagedEvent = await baseQuery
				.Skip((request.PageIndex - 1) * request.PageSize)
				.Take(request.PageSize)
				.ToListAsync();

			return new EventManageResponse
			{
				Stats = new StatsDTO
				{
					CartOne = CalculateStatItem(total, previousCounts.TotalEvent),
					CartTwo = CalculateStatItem(active, previousCounts.ActiveEvent),
					CartThree = CalculateStatItem(stop, previousCounts.StopEvent),
					CartFour = CalculateStatItem(pending, previousCounts.PendingEvent)
				},
				Events = new BasePaginatedList<EventInfoDTO>(
				_mapper.Map<List<EventInfoDTO>>(pagedEvent),
				total,
				request.PageIndex,
				request.PageSize)
			};
		}

		private async Task<(int TotalEvent, int ActiveEvent, int StopEvent, int PendingEvent)>
		GetPreviousEventCountsAsync(DateTime thirtyDaysAgo)
		{
			var previousTotal = await _unitOfWork.GetRepository<Event>()
				.Entities
				.CountAsync(u => u.CreatedTime < thirtyDaysAgo);

			var previousActive = await _unitOfWork.GetRepository<Event>()
				.Entities
				.CountAsync(u => u.Status == Status.Active.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousStop = await _unitOfWork.GetRepository<Event>()
				.Entities
				.CountAsync(u => u.Status == Status.Delete.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousPending = await _unitOfWork.GetRepository<Event>()
				.Entities
				.CountAsync(u => u.Status == Status.InActive.ToString() && u.CreatedTime < thirtyDaysAgo);

			return (previousTotal, previousActive, previousStop, previousPending);
		}

		public async Task<TransactionManageResponse> GetTransactionManageData(GetTransactionManageRequest request)
		{
			var thirtyDaysAgo = DateTime.UtcNow.AddDays(-30);

			var baseQuery = _unitOfWork.GetRepository<Transaction>().Entities.Include(b => b.User).AsQueryable();

			if (!string.IsNullOrEmpty(request.Search))
				baseQuery = baseQuery.Where(b =>
									b.User.LastName.Contains(request.Search) ||
														b.Description.Contains(request.Search));

			if (!string.IsNullOrEmpty(request.Status))
				baseQuery = baseQuery.Where(b => b.Status == request.Status);
			var total = baseQuery.Count();
			var active = baseQuery.Count(b => b.Status == PaymentStatus.Completed.ToString());
			var stop = baseQuery.Count(b => b.Status == PaymentStatus.Failed.ToString());
			var pending = baseQuery.Count(b => b.Status == PaymentStatus.Pending.ToString());
			var previousCounts = await GetPreviousTransactionCountsAsync(thirtyDaysAgo);


			IOrderedQueryable<Transaction> orderedQuery;
			if (string.IsNullOrEmpty(request.SortBy))
			{
				orderedQuery = request.IsDescending
					? baseQuery.OrderByDescending(u => u.CreatedTime)
					: baseQuery.OrderBy(u => u.CreatedTime);
			}
			else
			{
				orderedQuery = request.IsDescending
					? baseQuery.OrderByDescending(u => EF.Property<object>(u, request.SortBy))
					: baseQuery.OrderBy(u => EF.Property<object>(u, request.SortBy));
			}

			var pagedTransaction = await orderedQuery
				.Skip((request.PageIndex - 1) * request.PageSize)
				.Take(request.PageSize)
				.ToListAsync();


			return new TransactionManageResponse
			{
				Stats = new StatsDTO
				{
					CartOne = CalculateStatItem(total, previousCounts.TotalTransaction),
					CartTwo = CalculateStatItem(active, previousCounts.ActiveTransaction),
					CartThree = CalculateStatItem(stop, previousCounts.PendingTransaction),
					CartFour = CalculateStatItem(pending, previousCounts.StopTransaction)
				},
				Transactions = new BasePaginatedList<TransactionInfoDTO>(
					_mapper.Map<List<TransactionInfoDTO>>(pagedTransaction),
					total,
					request.PageIndex,
					request.PageSize)
			};
		}

		private async Task<(int TotalTransaction, int ActiveTransaction, int StopTransaction, int PendingTransaction)>
	GetPreviousTransactionCountsAsync(DateTime thirtyDaysAgo)
		{
			var previousTotal = await _unitOfWork.GetRepository<Transaction>()
				.Entities
				.CountAsync(u => u.CreatedTime < thirtyDaysAgo);

			var previousActive = await _unitOfWork.GetRepository<Transaction>()
				.Entities
				.CountAsync(u => u.Status == PaymentStatus.Completed.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousStop = await _unitOfWork.GetRepository<Transaction>()
				.Entities
				.CountAsync(u => u.Status == PaymentStatus.Failed.ToString() && u.CreatedTime < thirtyDaysAgo);

			var previousPending = await _unitOfWork.GetRepository<Transaction>()
				.Entities
				.CountAsync(u => u.Status == PaymentStatus.Pending.ToString() && u.CreatedTime < thirtyDaysAgo);

			return (previousTotal, previousActive, previousStop, previousPending);
		}
	}
}
