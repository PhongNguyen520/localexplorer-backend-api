namespace LocalExplorer.Services.Services
{
	public class CollectionService : ICollectionService
	{
		private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IMapper _mapper;

		public CollectionService(IUnitOfWork unitOfWork, IUserContextService userContextService, IMapper mapper)
		{
			_unitOfWork = unitOfWork;
            _userContextService = userContextService;
            _mapper = mapper;
		}

		public async Task<BasePaginatedList<GetCollectionResponse>> GetCollections(int index, int pagesize)
		{
            var userId = _userContextService.GetUserId();

            var query = _unitOfWork.GetRepository<Collection>().Entities.Include(s => s.Bookmarks).Where(s => s.UserId == userId && s.Status == Status.Active.ToString());

			var pagging = await _unitOfWork.GetRepository<Collection>().GetPagging(query, index, pagesize);

			var result = _mapper.Map<BasePaginatedList<GetCollectionResponse>>(pagging);

			return result;
		}

		public async Task<string> CreateCollection(CreateCollectionRequest request)
		{
            var userId = _userContextService.GetUserId();

            var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Name.Equals(request.Name) && s.UserId == userId);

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
				UserId = userId,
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
            var userId = _userContextService.GetUserId();

            var collection = await _unitOfWork.GetRepository<Collection>().FirstOrDefaultAsync(s => s.Id == id) ?? 
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);

			if (collection.UserId != userId)
			{
				throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<Collection>().DeleteAsync(id);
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
