using LocalExplorer.Services.DTOs.BusinessServiceDTO;

namespace LocalExplorer.Services.Services
{
	public class ServiceBusinessService : IServiceBusinessService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IMapper _mapper;
		private readonly IHttpContextAccessor _httpContextAccessor;

		public ServiceBusinessService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
		}

		public async Task<string> CreateBusinessService(CreateServiceRequest request)
		{
			var business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == request.BusinessId);

			if (business == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				var result = _mapper.Map<Service>(request);
				result.Status = Status.Active.ToString();
				result.CreatedTime = DateTime.Now;
				await _unitOfWork.GetRepository<Service>().InsertAsync(result);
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

		public async Task<string> UpdateBusinessService(UpdateServiceRequest request)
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

			var repo = _unitOfWork.GetRepository<Service>();

			var businessService = await repo.FirstOrDefaultAsync(s => s.Id == request.Id) ?? null;

			if (businessService == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			businessService = _mapper.Map<Service>(request);
			_unitOfWork.BeginTransaction();
			try
			{
				businessService.LastUpdatedBy = userId;
				businessService.LastUpdatedTime = DateTime.Now;
				await repo.UpdateAsync(businessService);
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

		public async Task<string> DeleteBusinessService(Guid id)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);
			}
			var repo = _unitOfWork.GetRepository<Service>();

			var businessService = await repo.FirstOrDefaultAsync(s => s.Id == id) ?? null;

			if (businessService == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				businessService.Status = Status.Delete.ToString();
				businessService.DeletedBy = userId;
				businessService.DeletedTime = DateTime.Now;
				await repo.UpdateAsync(businessService);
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
