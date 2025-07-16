namespace LocalExplorer.Services.Services
{
    public class BookmarkService : IBookmarkService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IUserContextService _userContextService;
		private readonly IMapper _mapper;

		public BookmarkService(IUnitOfWork unitOfWork , IUserContextService userContextService, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
            _userContextService = userContextService;
			_mapper = mapper;
		}

		public async Task<BasePaginatedList<GetBookmarkResponse>> GetBookmarks(Guid id, int index, int pagesize)
		{
            var userId = _userContextService.GetUserId();

            var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Id == id && s.Status == Status.Active.ToString()) ??
							throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (collection.UserId != userId)
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			var query = _unitOfWork.GetRepository<Bookmark>().Entities.Include(s => s.Business).Where(s => s.CollectionId == id && s.Status == Status.Active.ToString());

			var pagging = await _unitOfWork.GetRepository<Bookmark>().GetPagging(query, index, pagesize);

			var result = _mapper.Map<BasePaginatedList<GetBookmarkResponse>>(pagging);

			return result;
		}

		public async Task<string> CreateBookmark(CreateBookmarkRequest request)
		{
            var userId = _userContextService.GetUserId();

            _unitOfWork.BeginTransaction();
			try
			{
				Guid collectionId;

				if (request.CollectionId == null && request.Collection != null)
				{
                    var isExistCollection = await _unitOfWork.GetRepository<Collection>().Entities.AnyAsync(s => s.Name.Equals(request.Collection.Name) && s.UserId == userId);

                    if (isExistCollection)
                    {
                        throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageCollectionName);
                    }

                    var newCollection = new Collection()
					{
						Id = Guid.NewGuid(),
						Name = request.Collection.Name,
						Note = request.Collection.Note ?? "Danh sách của tôi",
						Status = Status.Active.ToString(),
						UserId = userId,
						CreatedTime = DateTime.UtcNow,
					};

					await _unitOfWork.GetRepository<Collection>().InsertAsync(newCollection);
					collectionId = newCollection.Id;
				}
				else
				{
                    var existingBookmark = await _unitOfWork.GetRepository<Bookmark>().FirstOrDefaultAsync(s => s.CollectionId == request.CollectionId && s.BusinessId == request.BusinessId);

                    if (existingBookmark != null)
                    {
                        throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageExistedBookmark);
                    }

                    var isExistCollection = await _unitOfWork.GetRepository<Collection>().Entities.AnyAsync(s => s.Id == request.CollectionId);

                    if (!isExistCollection)
                    {
                        throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
                    }

                    collectionId = request.CollectionId!.Value;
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

                var business = await _unitOfWork.GetRepository<Business>().FindAsync(request.BusinessId);
                if (business == null)
                {
                    throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
                }
                business.FavoriteCount += 1;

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
			var userId = _userContextService.GetUserId();

			var bookmark = await _unitOfWork.GetRepository<Bookmark>().FirstOrDefaultAsync(s => s.Id == id) ??
							throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

            var business = await _unitOfWork.GetRepository<Business>().FindAsync(bookmark.BusinessId);
            if (business == null)
            {
                throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
            }

            _unitOfWork.BeginTransaction();
			try
            {
                business.FavoriteCount -= 1;
                await _unitOfWork.GetRepository<Bookmark>().DeleteAsync(id);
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
