using LocalExplorer.Repositories.Entities;
using Microsoft.AspNetCore.Identity;

namespace LocalExplorer.Services.Services
{
	public class UserService : IUserService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IUploadImageService _uploadImageService;
		private readonly UserManager<User> _userManager;
		private readonly IMapper _mapper;

		public UserService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUploadImageService uploadImageService, UserManager<User> userManager)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
			_uploadImageService = uploadImageService;
			_userManager = userManager;
		}

		public async Task<BasePaginatedList<AdminGetAccountResponse>> AdminGetListAccount(int index, int pageSize)
		{
			var repo = _unitOfWork.GetRepository<User>();
			var query = repo.Entities.OrderBy(s => s.CreatedTime);

			var pagging = await repo.GetPagging(query, index, pageSize);

			var result = _mapper.Map<BasePaginatedList<AdminGetAccountResponse>>(pagging);

			for (int i = 0; i < pagging.Items.Count; i++)
			{
				var user = pagging.Items[i];
				var roles = await _userManager.GetRolesAsync(user);
				result.Items[i].Role = roles.FirstOrDefault() ?? string.Empty;
			}

			return result;
		}

		public async Task<GetProfileResponse> GetProfile()
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);

			var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == Guid.Parse(userId)) ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);

			var result = _mapper.Map<GetProfileResponse>(user);

			return result;
		}

		public async Task<string> UpdateProfile(UpdateProfileRequest request)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);

			var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == Guid.Parse(userId)) ??
							throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUnauthorized);

            user.FirstName = request.FirstName;
			user.LastName = request.LastName;
			user.DOB = request.DOB;
			user.Gender = request.Gender;

			if (request.Avatar != null) user.Avatar = await _uploadImageService.UploadImageAsync(request.Avatar);

			_unitOfWork.BeginTransaction();
			try
			{
				await _unitOfWork.GetRepository<User>().UpdateAsync(user);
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

		public async Task<string> BanAccount(Guid id)
		{
			var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == id) 
						?? throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserNotFound);

			switch (user.Status)
			{
				case nameof(UserStatus.Banned):
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserIsUnactive);
				case nameof(UserStatus.Deleted):
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserDeleted);
				default:
					user.Status = UserStatus.Banned.ToString();
					break;
			}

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

		public async Task<string> DeleteAccount(Guid id)
		{
			var user = await _unitOfWork.GetRepository<User>().FirstOrDefaultAsync(s => s.Id == id)
						?? throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserNotFound);

			switch (user.Status)
			{
				case nameof(UserStatus.Banned):
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserIsUnactive);
				case nameof(UserStatus.Deleted):
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageUserDeleted);
				default:
					user.Status = UserStatus.Deleted.ToString();
					break;
			}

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
	}
}
