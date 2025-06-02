using LocalExplorer.Services.DTOs.EventDTO;

namespace LocalExplorer.Services.Services
{
	public class EventService : IEventService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUploadImageService _uploadImageService;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public EventService(IUnitOfWork unitOfWork, IMapper mapper, IUploadImageService uploadImageService, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_uploadImageService = uploadImageService;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<string> CreateEvent(CreateEventRequest request)
		{
			_unitOfWork.BeginTransaction();
			try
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
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			if (request == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNothingChange);
			}

			var repo = _unitOfWork.GetRepository<Event>();

			var businessEvent = await repo.FirstOrDefaultAsync(s => s.Id == request.Id) ?? null;

			if (businessEvent == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			businessEvent = _mapper.Map<Event>(request);
			businessEvent.Image = await _uploadImageService.UploadImageAsync(request.Image);
			_unitOfWork.BeginTransaction();
			try
			{
				businessEvent.LastUpdatedBy = userId;
				businessEvent.LastUpdatedTime = DateTime.Now;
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
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}
			var repo = _unitOfWork.GetRepository<Event>();

			var businessEvent = await repo.FirstOrDefaultAsync(s => s.Id == id) ?? null;

			if (businessEvent == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				businessEvent.Status = Status.Delete.ToString();
				businessEvent.DeletedBy = userId;
				businessEvent.DeletedTime = DateTime.Now;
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
	}
}
