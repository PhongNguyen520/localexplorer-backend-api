namespace LocalExplorer.Services.Services
{
	public class FeedbackService : IFeedbackService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IUploadImageService _uploadImageService;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public FeedbackService(IUnitOfWork unitOfWork, IMapper mapper, IUploadImageService uploadImageService, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_uploadImageService = uploadImageService;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<BasePaginatedList<GetFeedbackResponse>> GetListFeedback(Guid id, int index, int pageSize)
		{
			var query = _unitOfWork.GetRepository<Feedback>().Entities.Include(s => s.Images)
																				.Include(s => s.User)
																				.Where(s => s.BusinessId == id);
			var pagging = await _unitOfWork.GetRepository<Feedback>().GetPagging(query, index, pageSize);

			return _mapper.Map<BasePaginatedList<GetFeedbackResponse>>(pagging);
		}

		public async Task<string> CreateFeedback(CreateFeedbackRequest request)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);

			var business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == request.BusinessId) ??
							throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (request.Rating < 1 || request.Rating > 5)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidRating);
			}

			var feedback = new Feedback()
			{
				Id = Guid.NewGuid(),
				Title = request.Title,
				Content = request.Content,
				BusinessId = business.Id,
				Status = Status.Active.ToString(),
				Rating = request.Rating,
				UserId = Guid.Parse(userId),
				CreatedTime = DateTime.UtcNow,
				Images = new List<FeedbackImage>()
			};

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<Feedback>().InsertAsync(feedback);
				business.TotalFeedback++;
				business.AvgRating = (float)Math.Round((business.AvgRating * (business.TotalFeedback - 1) + feedback.Rating) / business.TotalFeedback, 1);
				if (request.Images != null)
				{
					var imageUrls = await _uploadImageService.UploadListImageAsync(request.Images);
					feedback.Images = imageUrls.Select(url => new FeedbackImage
					{
						Id = Guid.NewGuid(),
						ImageUrl = url,
						CreatedTime = DateTime.UtcNow,
						Status = Status.Active.ToString()
					}).ToList();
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

		public async Task<string> BusinessRelyFeedback(UpdateRelyFeedbackRequest request)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			var feedback = await _unitOfWork.GetRepository<Feedback>().Entities.Include(s => s.Business).FirstOrDefaultAsync(s => s.Id == request.Id && s.Status == Status.Active.ToString());

			if (feedback == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			if (feedback.Business.UserId != Guid.Parse(userId))
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			feedback.Response = request.Response;

			_unitOfWork.BeginTransaction();
			try
			{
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

		public async Task<string> DeleteFeedback(Guid id)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}
			var repo = _unitOfWork.GetRepository<Feedback>();

			var feedback = await repo.FirstOrDefaultAsync(s => s.Id == id) ?? null;

			if (feedback == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				feedback.Status = Status.Delete.ToString();
				feedback.DeletedBy = userId;
				feedback.DeletedTime = DateTime.Now;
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
