using System.Globalization;

namespace LocalExplorer.Services.Services
{
	public class EventService : IEventService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUploadImageService _uploadImageService;
        private readonly IUserContextService _userContextService;

        public EventService(IUnitOfWork unitOfWork, IMapper mapper, IUploadImageService uploadImageService, IUserContextService userContextService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_uploadImageService = uploadImageService;
            _userContextService = userContextService;
        }

		public async Task<string> CreateEvent(CreateEventRequest request)
        {
            var result = _mapper.Map<Event>(request);
            var image = _uploadImageService.UploadImageAsync(request.Image);
            if (image == null)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageFileNotFound);
            }
            result.Image = image.Result;
            result.Status = Status.Active.ToString();
            result.CreatedTime = DateTime.Now;
            _unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<Event>().InsertAsync(result);
				await _unitOfWork.SaveAsync();

				_unitOfWork.CommitTransaction();

				return SuccessMessages.SuccessMessageCreate;
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<string> UpdateEvent(UpdateEventRequest request)
		{
            var startDate = ParseExactOrThrow(request.StartDate, nameof(request.StartDate));
            var endDate = ParseExactOrThrow(request.EndDate, nameof(request.EndDate));
            if (startDate > endDate)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidDateRange);
            }
            var userId = _userContextService.GetUserId();

            if (request == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNothingChange);
			}

			var repo = _unitOfWork.GetRepository<Event>();

			var businessEvent = await repo.Entities.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.Id) ?? null;

			if (businessEvent == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}
			var businessId = businessEvent.BusinessId;
			businessEvent = _mapper.Map<Event>(request);
			businessEvent.Image = await _uploadImageService.UploadImageAsync(request.Image);
			businessEvent.BusinessId = businessId;
			businessEvent.StartDate = startDate;
			businessEvent.EndDate = endDate;
			businessEvent.Status = Status.Active.ToString();
            businessEvent.LastUpdatedBy = userId.ToString();
            businessEvent.LastUpdatedTime = DateTime.Now;
            _unitOfWork.BeginTransaction();
			try
			{
				await repo.UpdateAsync(businessEvent);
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

		public async Task<string> DeleteEvent(Guid id)
		{
            var userId = _userContextService.GetUserId();
            var repo = _unitOfWork.GetRepository<Event>();

			var businessEvent = await repo.FirstOrDefaultAsync(s => s.Id == id) ?? null;

			if (businessEvent == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				await repo.DeleteAsync(id);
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

        private DateTime ParseExactOrThrow(string input, string fieldName)
        {
            if (!DateTime.TryParseExact(input, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), $"{fieldName}: {ErrorMessages.ErrorMessageInvalidFormatDate}");
            }
            return date;
        }

    }
}
