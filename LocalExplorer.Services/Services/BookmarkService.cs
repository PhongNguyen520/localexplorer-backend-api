using LocalExplorer.Services.DTOs.BookmarkDTO;
using LocalExplorer.Services.DTOs.BusinessDTO;

namespace LocalExplorer.Services.Services
{
	public class BookmarkService : IBookmarkService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _contextAccessor;
		private readonly IMapper _mapper;

		public BookmarkService(IUnitOfWork unitOfWork , IHttpContextAccessor contextAccessor, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
			_contextAccessor = contextAccessor;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GetBookmarkResponse>> GetBookmarks(Guid id, int index, int pagesize)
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

			var query = _unitOfWork.GetRepository<Bookmark>().Entities.Include(s => s.Business).Where(s => s.CollectionId == id);

			var pagging = await _unitOfWork.GetRepository<Bookmark>().GetPagging(query, index, pagesize);

			var result = _mapper.Map<BasePaginatedList<GetBookmarkResponse>>(pagging);

			return result;
		}

		public async Task<string> CreateBookmark(CreateBookmarkRequest request)
		{
			var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				Guid collectionId;

				if (request.CollectionId == null && request.Collection != null)
				{
					var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Name.Equals(request.Collection.Name) && s.UserId == Guid.Parse(userId));

					if (collection != null)
					{
						throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageCollectionName);
					}
					var newCollection = new Collection()
					{
						Id = Guid.NewGuid(),
						Name = request.Collection.Name,
						Note = request.Collection.Note ?? "Danh sách của tôi",
						Status = Status.Active.ToString(),
						UserId = Guid.Parse(userId),
						CreatedTime = DateTime.UtcNow,
					};

					await _unitOfWork.GetRepository<Collection>().InsertAsync(newCollection);
					collectionId = newCollection.Id;
				}
				else
				{
					var existingCollection = await _unitOfWork.GetRepository<Collection>()
						.FirstOrDefaultAsync(s => s.Id == request.CollectionId);

					if (existingCollection == null)
					{
						throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
					}

					collectionId = existingCollection.Id;
				}

				var newBookmark = new Bookmark()
				{
					Id = Guid.NewGuid(),
					Note = string.Empty,
					Status = Status.Active.ToString(),
					BusinessId = request.BusinessId,
					CollectionId = collectionId,
					CreatedTime = DateTime.UtcNow,
				};

				await _unitOfWork.GetRepository<Bookmark>().InsertAsync(newBookmark);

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

		public async Task<string> DeleteBookmark(Guid id)
		{
			var userId = _contextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}

			var bookmark = await _unitOfWork.GetRepository<Bookmark>().FirstOrDefaultAsync(s => s.Id == id && s.Status == Status.Active.ToString());

			if (bookmark == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				bookmark.Status = Status.Delete.ToString();
				bookmark.DeletedBy = userId;
				bookmark.DeletedTime = DateTime.UtcNow;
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
