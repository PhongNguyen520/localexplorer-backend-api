namespace LocalExplorer.Services.Services
{
	public class ScheduleService : IScheduleService
	{
		private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
		private readonly IAIPlanAnalyzerService _analyzerService;
        private readonly IMapper _mapper;

		public ScheduleService(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper, IAIPlanAnalyzerService analyzerService)
		{
			_unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
			_analyzerService = analyzerService;
		}

		public async Task<string> CreateSchedule(CreateScheduleRequest request)
		{
            var userId = _userContextService.GetUserId();

            if (request.StartDate > request.EndDate)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidDateRange);
			}

            var listDay = GenerateDays(request.StartDate, request.EndDate);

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
				UserId = userId,
				Days = listDay
			};

			_unitOfWork.BeginTransaction();
			try
			{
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

        public async Task<GetScheduleDetailResponse> CreateScheduleByAI(CreateScheduleByAIRequest request)
        {
            var userId = _userContextService.GetUserId();

            if (request.StartDate > request.EndDate)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidDateRange);
            }
			var aiGenerateDays = await _analyzerService.GenerateDaysFromScheduleAsync(request);
            var listDay = _mapper.Map<List<Day>>(aiGenerateDays);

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
                UserId = userId,
                Days = listDay
            };

            var user = await _unitOfWork.GetRepository<User>().Entities.FirstOrDefaultAsync(s => s.Id == userId);
			user.ScheduleCount = user.ScheduleCount - 1;

            _unitOfWork.BeginTransaction();
            try
            {
                await _unitOfWork.GetRepository<Schedule>().InsertAsync(result);
                await _unitOfWork.SaveAsync();

                _unitOfWork.CommitTransaction();

				return await GetScheduleDetail(result.Id);
            }
            catch
            {
                _unitOfWork.RollBack();
                throw;
            }
        }

        public async Task<BasePaginatedList<GetScheduleHistoryResponse>> GetScheduleHistory(int index, int pageSize)
		{
            var userId = _userContextService.GetUserId();

            IQueryable<Schedule> list = _unitOfWork.GetRepository<Schedule>().Entities.Where(s => s.UserId == userId && s.Status != Status.Delete.ToString()).OrderByDescending(s => s.StartDate);
			BasePaginatedList<Schedule> result = await _unitOfWork.GetRepository<Schedule>().GetPagging(list, index, pageSize);

			return _mapper.Map<BasePaginatedList<GetScheduleHistoryResponse>>(result);
		}

		public async Task<GetScheduleDetailResponse> GetScheduleDetail(Guid id)
		{
            var userId = _userContextService.GetUserId();

            Schedule? schedule = await _unitOfWork.GetRepository<Schedule>().Entities
				.Include(s => s.Days)
					.ThenInclude(d => d.Activities)
						.ThenInclude(a => a.ActivityType)
				.FirstOrDefaultAsync(s => s.Id == id);

			if (schedule == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			if (schedule.UserId != userId)
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}
			schedule.Days = schedule.Days
				.Where(d => d.Status == Status.Active.ToString())
				.OrderBy(s => s.DateTime)
				.Select(d =>
				{
					d.Activities = d.Activities
						.Where(a => a.Status == Status.Active.ToString())
						.OrderBy(s => s.Timeline)
						.ToList();
					return d;
				}).ToList();
			GetScheduleDetailResponse result = _mapper.Map<GetScheduleDetailResponse>(schedule);

			var allActivities = result.Days.SelectMany(d => d.Activities).ToList();

			// 1. Lấy danh sách tất cả BusinessId
			var businessIds = allActivities
				.Where(a => a.BusinessId.HasValue)
				.Select(a => a.BusinessId.Value)
				.Distinct()
				.ToList();

			// 2. Truy xuất toàn bộ businesses trong 1 lần
			var businesses = await _unitOfWork.GetRepository<Business>()
				.Entities
				.Where(b => businessIds.Contains(b.Id))
				.ToDictionaryAsync(b => b.Id);

			// 3. Gán business đã map vào từng activity
			foreach (var activity in allActivities)
			{
				if (activity.BusinessId.HasValue && businesses.TryGetValue(activity.BusinessId.Value, out var business))
				{
					activity.Business = _mapper.Map<GetBusinessInActivityResponse>(business);
				}
			}

			return result;
		}

		public async Task<string> UpdateScheduleInformation(UpdateScheduleRequest request)
		{
            var userId = _userContextService.GetUserId();

            Schedule? schedule = await _unitOfWork.GetRepository<Schedule>().Entities.FirstOrDefaultAsync(s => s.Id == request.Id && s.Status == Status.Active.ToString()) ?? 
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (userId != schedule.UserId)
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			if (schedule.EndDate < DateTime.UtcNow)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageCantNotUpdateSchedule);
			}

			List<Day> days = await _unitOfWork.GetRepository<Day>().Entities.Where(s => s.ScheduleId == request.Id && s.Status == Status.Active.ToString()).OrderBy(d => d.DateTime).ToListAsync();

			if (schedule.StartDate != request.StartDate && schedule.EndDate != request.EndDate)
			{
				UpdateScheduleDays(schedule, days, request.StartDate, request.EndDate);
			}

			schedule.Name = request.Name;
			schedule.Description = request.Description;
			schedule.StartDate = request.StartDate;
			schedule.EndDate = request.EndDate;
			schedule.Budget = request.Budget;
			schedule.Vehicle = request.Vehicle;
			schedule.Destination = request.Destination;
			schedule.MemberNumber = request.MemberNumber;
			schedule.Accommodation = request.Accommodation;

			_unitOfWork.BeginTransaction();
			try
			{
				foreach (Day day in days)
				{
					if (day.Id == Guid.Empty)
					{
						await _unitOfWork.GetRepository<Day>().InsertAsync(day);
					}
				}
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return SuccessMessages.SuccessMessageTaskCompleted;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<string> UpdateDayAndActivityInSchedule(UpdateDayRequest request)
		{
            var userId = _userContextService.GetUserId();

            Day? day = await _unitOfWork.GetRepository<Day>().Entities.Include(s => s.Schedule).FirstOrDefaultAsync(s => s.Id == request.Id && s.Status == Status.Active.ToString()) ?? 
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (userId != day.Schedule.UserId)
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			if (day.Schedule.EndDate < DateTime.UtcNow)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageCantNotUpdateSchedule);
			}

			day.Note = request.Note;
			day.Title = request.Title;
			day.LastUpdatedBy = userId.ToString();
			day.LastUpdatedTime = DateTime.UtcNow;

			List<Activity> activities = await _unitOfWork.GetRepository<Activity>().Entities.Where(s => s.DayId == day.Id && s.Status == Status.Active.ToString()).ToListAsync();

			var activityDict = request.Activities.Where(x => x.Id != Guid.Empty).ToDictionary(x => x.Id);

			foreach (Activity activity in activities)
			{
				if (activityDict.TryGetValue(activity.Id, out var update))
				{
					activity.Timeline = update.Timeline;
					activity.Note = update.Note;
					activity.Description = update.Description;
					activity.BusinessId = update.BusinessId ?? Guid.Empty;
					activity.ActivityTypeId = update.ActivityTypeId;
					activity.LastUpdatedBy = userId.ToString();
					activity.LastUpdatedTime = DateTime.UtcNow;
				}
				else
				{
					activity.Status = Status.Delete.ToString();
					activity.DeletedBy = userId.ToString();
					activity.DeletedTime = DateTime.UtcNow;
				}
			}

			_unitOfWork.BeginTransaction();
			try
			{
				var newActivities = request.Activities.Where(a => a.Id == Guid.Empty)
														.Select(a => new Activity
														{
															Id = Guid.NewGuid(),
															Note = a.Note,
															Description = a.Description,
															Status = Status.Active.ToString(),
															BusinessId = a.BusinessId ?? null,
															Timeline = a.Timeline,
															CreatedTime = DateTime.UtcNow,
															DayId = day.Id,
															ActivityTypeId = a.ActivityTypeId,
														}).ToList();

				_unitOfWork.GetRepository<Activity>().InsertRange(newActivities);

				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return SuccessMessages.SuccessMessageTaskCompleted;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<string> DeleteSchedule(Guid id)
		{
            var userId = _userContextService.GetUserId();

            Schedule? schedule = await _unitOfWork.GetRepository<Schedule>().FirstOrDefaultAsync(s => s.Id == id && s.UserId == userId && s.Status != Status.Delete.ToString()) ?? 
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			_unitOfWork.BeginTransaction();
			try
			{
				schedule.Status = Status.Delete.ToString();
				await _unitOfWork.GetRepository<Schedule>().UpdateAsync(schedule);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				return SuccessMessages.SuccessMessageTaskCompleted;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		// Xử lý trường hợp Traveler thay đổi StartDate và EndDate của Schedule
		private void UpdateScheduleDays(Schedule schedule, List<Day> days, DateTime newStart, DateTime newEnd)
		{
			int oldTotalDays = (schedule.EndDate - schedule.StartDate).Days + 1;
			int newTotalDays = (newEnd - newStart).Days + 1;
			int dayGap = oldTotalDays - newTotalDays;

			if (dayGap > 0) // Trường hợp Day giảm
			{
				// Xóa số Day dư
				List<Day> daysToRemove = days.OrderByDescending(d => d.DateTime)
										.Take(dayGap)
										.ToList();
				foreach (Day day in daysToRemove)
				{
					day.Status = Status.Delete.ToString();
					day.DeletedTime = DateTime.UtcNow;
					day.DeletedBy = schedule.UserId.ToString();
				}

				// Thay đổi DateTime của từng Day
				List<Day> remainingDays = days.Except(daysToRemove).ToList();
				DateTime currentDate = newStart;
				foreach (Day day in remainingDays)
				{
					day.DateTime = currentDate;
					currentDate = currentDate.AddDays(1);
				}
			}
			else if (dayGap < 0) // Trường hợp Day tăng
			{
				// Thay đổi DateTime của từng Day
				DateTime currentDate = newStart;
				foreach (var day in days)
				{
					day.DateTime = currentDate;
					currentDate = currentDate.AddDays(1);
				}

				// Thêm Day bị thiếu
				for (int i = 1; i <= dayGap * (-1); i++)
				{
					days.Add(new Day
					{
						Id = Guid.Empty,
						CreatedTime = DateTime.UtcNow,
						DateTime = currentDate,
						DayNumber = days.Count + i,
						Title = string.Empty,
						Note = string.Empty,
						Status = Status.Active.ToString(),
						ScheduleId = schedule.Id,
					});
					currentDate = currentDate.AddDays(1);
				}
			}
			else
			{
				DateTime currentDate = newStart;
				foreach (Day day in days)
				{
					day.DateTime = currentDate;
					currentDate = currentDate.AddDays(1);
				}
			}
		}

        private List<Day> GenerateDays(DateTime startDate, DateTime endDate)
        {
            var numberOfDays = (endDate - startDate).Days + 1;
            var days = new List<Day>();

            for (int i = 1; i <= numberOfDays; i++)
            {
                days.Add(new Day
                {
                    Id = Guid.NewGuid(),
                    DayNumber = i,
                    Title = $"Ngày {i}",
                    Note = $"Hoạt động trong ngày {i}",
                    DateTime = startDate.AddDays(i - 1),
                    Status = Status.Active.ToString()
                });
            }

            return days;
        }

    }
}
