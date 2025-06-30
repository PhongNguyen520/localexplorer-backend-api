using LocalExplorer.Repositories.Entities;

namespace LocalExplorer.Services.Services
{
	public class NotificationService : INotificationService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly INotificationSender _notificationSender;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;
		private readonly ILogger<NotificationService> _logger;

		public NotificationService(IUnitOfWork unitOfWork, INotificationSender notificationSender, ILogger<NotificationService> logger, IUserContextService userContextService, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_notificationSender = notificationSender;
            _userContextService = userContextService;
            _logger = logger;
			_mapper = mapper;
		}

		public async Task<string> SendExpiringSoonNotifications()
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var targetDate = DateTime.UtcNow.Date.AddDays(4);
				var nextDate = targetDate.AddDays(1);

				var businesses = await _unitOfWork.GetRepository<Business>().Entities
					.Where(s => s.ExpiredTime >= targetDate && s.ExpiredTime < nextDate)
					.ToListAsync();

				foreach (var business in businesses)
				{
					Notification notify = new Notification()
					{
						Id = Guid.NewGuid(),
						Title = "Thông báo hết hạn",
						Content = "Doanh nghiệp của bạn sẽ hết hạn trong 5 ngày tới. Vui lòng gia hạn.",
						RelateId = business.Id,
						RelateName = "Business",
						IsRead = false,
						CreatedTime = DateTime.UtcNow,
						Status = Status.Active.ToString(),
						UserId = business.UserId,
					};

					await _unitOfWork.GetRepository<Notification>().InsertAsync(notify);

					await _notificationSender.SendNotificationToUserAsync(business.UserId, "Thông báo mới");
				}
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				_logger.LogInformation("Successfull");
				return SuccessMessages.SuccessMessageCreate;
			}
			catch (Exception ex)
			{
				_unitOfWork.RollBack();
				_logger.LogError(ex.Message);
				throw;
			}
		}

		public async Task<string> SendScheduleStartNotifications()
		{
			_unitOfWork.BeginTransaction();
			try
			{
				var targetDate = DateTime.UtcNow.Date.AddDays(1);
				var nextDate = targetDate.AddDays(1);

				var schedules = await _unitOfWork.GetRepository<Schedule>().Entities
					.Where(s => s.StartDate >= targetDate && s.StartDate < nextDate)
					.ToListAsync();

				foreach (var schedule in schedules)
				{
					Notification notify = new Notification()
					{
						Id = Guid.NewGuid(),
						Title = "Lịch trình du lịch sắp bắt đầu!!!",
						Content = "Lịch trình du lịch của bạn sẽ bắt đầu vào ngày mai. Đừng quên chuẩn bị đầy đủ hành lý để có một kỳ nghỉ thật trọn vẹn. Chúc bạn có những trải nghiệm tuyệt vời trong chuyến đi!",
						RelateId = schedule.Id,
						RelateName = "Schedule",
						IsRead = false,
						CreatedTime = DateTime.UtcNow,
						Status = Status.Active.ToString(),
						UserId = schedule.UserId,
					};

					await _unitOfWork.GetRepository<Notification>().InsertAsync(notify);

					await _notificationSender.SendNotificationToUserAsync(schedule.UserId, "Thông báo mới");
				}
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();
				_logger.LogInformation("Successfull");
				return SuccessMessages.SuccessMessageCreate;
			}
			catch (Exception ex)
			{
				_unitOfWork.RollBack();
				_logger.LogError(ex.Message);
				throw;
			}
		}

        public async Task<string> SendBusinessExpiredNotifications(List<Business> businesses)
        {
            _unitOfWork.BeginTransaction();
            try
            {
                foreach (var business in businesses)
                {
                    Notification notify = new Notification()
                    {
                        Id = Guid.NewGuid(),
                        Title = "Thông báo dừng hoạt động",
                        Content = $"Doanh nghiệp {business.Name} của bạn đã dừng hoạt động do hết hạn gói dịch vụ. Để doanh nghiệp hoạt động trở lại vui lòng gia hạn gói dịch vụ.",
                        RelateId = business.Id,
                        RelateName = "Business",
                        IsRead = false,
                        CreatedTime = DateTime.UtcNow,
                        Status = Status.Active.ToString(),
                        UserId = business.UserId,
                    };

                    await _unitOfWork.GetRepository<Notification>().InsertAsync(notify);

                    await _notificationSender.SendNotificationToUserAsync(business.UserId, "Thông báo mới");
                }
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                _logger.LogInformation("Successfull");
                return SuccessMessages.SuccessMessageCreate;
            }
            catch (Exception ex)
            {
                _unitOfWork.RollBack();
                _logger.LogError(ex.Message);
                throw;
            }
        }
        
		public async Task<string> CreateNotification(CreateNotificationRequest request)
		{
			var result = _mapper.Map<Notification>(request);
			
			result.IsRead = false;
			result.CreatedTime = DateTime.UtcNow;
			result.Status = Status.Active.ToString();

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<Notification>().InsertAsync(result);
				await _unitOfWork.SaveAsync();
				await _notificationSender.SendNotificationToUserAsync(request.UserId, "Thông báo mới");
				_unitOfWork.CommitTransaction();
				return SuccessMessages.SuccessMessageTaskCompleted;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<BasePaginatedList<GetNotificationResponse>> GetListNotification(int index, int pageSize)
		{
            var userId = _userContextService.GetUserId();
            var query = _unitOfWork.GetRepository<Notification>().Entities.Where(s => s.UserId == userId && s.Status == Status.Active.ToString()).OrderByDescending(s => s.CreatedTime);

			var paging = await _unitOfWork.GetRepository<Notification>().GetPagging(query, index, pageSize);

			var result = _mapper.Map<BasePaginatedList<GetNotificationResponse>>(paging);
			return result;
		}

		public async Task<GetNotificationResponse> GetNotificationDetail(Guid id)
		{
			var repo = _unitOfWork.GetRepository<Notification>();

			var query = await repo.FirstOrDefaultAsync(s => s.Id == id) ??
							throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (!query.IsRead)
			{
				_unitOfWork.BeginTransaction();
				try
				{
					query.IsRead = true;
					await repo.UpdateAsync(query);
					await _unitOfWork.SaveAsync();
					_unitOfWork.CommitTransaction();
				}
				catch
				{
					_unitOfWork.RollBack();
					throw;
				}
			}

			return _mapper.Map<GetNotificationResponse>(query);
		}

		public async Task<string> DeleteNotification(Guid id)
		{
            var userId = _userContextService.GetUserId();

            var repo = _unitOfWork.GetRepository<Notification>();

			var notification = await repo.FirstOrDefaultAsync(s => s.UserId == userId && s.Id == id) ??
							throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			_unitOfWork.BeginTransaction();
			try
			{
				notification.Status = Status.Delete.ToString();
				notification.DeletedTime = DateTime.UtcNow;
				notification.DeletedBy = userId.ToString();
				await repo.UpdateAsync(notification);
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

	}
}
