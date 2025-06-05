using LocalExplorer.Services.DTOs.CollectionDTO;

namespace LocalExplorer.Services.Services
{
	public class CollectionService : ICollectionService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _contextAccessor;
		private readonly IMapper _mapper;

		public CollectionService(IUnitOfWork unitOfWork, IHttpContextAccessor contextAccessor, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_contextAccessor = contextAccessor;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GetCollectionResponse>> GetCollections(int index, int pagesize)
		{
			var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			var query = _unitOfWork.GetRepository<Collection>().Entities.Where(s => s.UserId == Guid.Parse(userId) && s.Status == Status.Active.ToString());

			var pagging = await _unitOfWork.GetRepository<Collection>().GetPagging(query, index, pagesize);

			var result = _mapper.Map<BasePaginatedList<GetCollectionResponse>>(pagging);

			return result;
		}

		public async Task<string> CreateCollection(CreateCollectionRequest request)
		{
			var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Name.Equals(request.Name) && s.UserId == Guid.Parse(userId));

			if (collection != null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageCollectionName);
			}

			var newCollection = new Collection()
			{
				Id = Guid.NewGuid(),
				Name = request.Name,
				Note = request.Note ?? "Danh sách của tôi",
				Status = Status.Active.ToString(),
				UserId = Guid.Parse(userId),
				CreatedTime = DateTime.UtcNow,
			};

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<Collection>().InsertAsync(newCollection);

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

		public async Task<string> DeleteCollection(Guid id)
		{
			var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Id == id && s.Status == Status.Active.ToString());

			if (collection == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			if (collection.UserId != Guid.Parse(userId))
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				collection.Status = Status.Delete.ToString();
				collection.DeletedBy = userId;
				collection.DeletedTime = DateTime.UtcNow;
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
