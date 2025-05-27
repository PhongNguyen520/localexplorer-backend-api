using LocalExplorer.Services.DTOs.ScheduleDTO;

namespace LocalExplorer.Services.Services
{
	public class ScheduleService : IScheduleService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IMapper _mapper;

		public ScheduleService(IUnitOfWork unitOfWork, IHttpContextAccessor httpContextAccessor, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_httpContextAccessor = httpContextAccessor;
			_mapper = mapper;
		}

		public async Task<string> CreateSchedule(CreateScheduleRequest request)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageMissingClaims);
			}

			if (request.StartDate > request.EndDate)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidDateRange);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				var listDay = _mapper.Map<List<Day>>(request.Days);
				
				foreach (Day day in listDay)
				{
					day.Id = Guid.NewGuid();
					day.Status = Status.Active.ToString();
					foreach (var activity in day.Activities)
					{
						activity.Id = Guid.NewGuid();
						activity.Status = Status.Active.ToString();
					}
				}

				Schedule result = new Schedule()
				{
					Id = Guid.NewGuid(),
					Name = request.Name,
					Description = request.Description,
					StartDate = request.StartDate,
					EndDate = request.EndDate,
					Budget = request.Budget,
					Vehicle = request.Vehicle,
					Destination = request.Destination,
					MemberNumber = request.MemberNumber,
					Accommodation = request.Accommodation,
					Status = Status.Active.ToString(),
					UserId = Guid.Parse(userId),
					Days = listDay
				};

				await _unitOfWork.GetRepository<Schedule>().InsertAsync(result);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return result.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<BasePaginatedList<GetScheduleHistoryResponse>> GetScheduleHistory(int index, int pageSize)
		{
			string userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageMissingClaims);
			}

			IQueryable<Schedule> list = _unitOfWork.GetRepository<Schedule>().Entities.Where(s => s.UserId == Guid.Parse(userId));
			BasePaginatedList<Schedule> result = await _unitOfWork.GetRepository<Schedule>().GetPagging(list, index, pageSize);

			return _mapper.Map<BasePaginatedList<GetScheduleHistoryResponse>>(result);
		}

	}
}
