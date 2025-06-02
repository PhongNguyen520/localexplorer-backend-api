using LocalExplorer.Services.DTOs.BusinessDTO;
using LocalExplorer.Services.DTOs.EventDTO;
using LocalExplorer.Services.DTOs.FeedbackDTO;
using LocalExplorer.Services.DTOs.BusinessTypeDTO;

namespace LocalExplorer.Services.Services
{
	public class BusinessProfileService : IBusinessProfileService
	{
		private readonly IUnitOfWork _unitOfWork;
		private readonly IHttpContextAccessor _httpContextAccessor;
		private readonly IUploadImageService _uploadImageService;
		private readonly IMapper _mapper;

		public BusinessProfileService(IUnitOfWork unitOfWork, IMapper mapper, IHttpContextAccessor httpContextAccessor, IUploadImageService uploadImageService)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
			_httpContextAccessor = httpContextAccessor;
			_uploadImageService = uploadImageService;
		}

		public async Task<string> CreateBusiness(CreateBusinessRequest request)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUserNotFound);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				List<BusinessService> listService = new List<BusinessService>();

				#region Validation
				foreach (var id in request.Services)
				{
					BusinessService item = new BusinessService()
					{
						ServiceTypeId = id,
						Status = Status.Active.ToString(),
					};
					listService.Add(item);
				}

				var location = _unitOfWork.GetRepository<Location>().Entities.Any(s =>
					s.AddressDetail == request.Location.AddressDetail &&
					s.CountryCode == request.Location.CountryCode &&
					s.ProvinceCode == request.Location.ProvinceCode &&
					s.DistrictCode == request.Location.DistrictCode &&
					s.WardCode == request.Location.WardCode &&
					s.Status == Status.Active.ToString());

				if (location)
				{
					throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageInvalidAddress);
				}
				#endregion
                Business result = new Business()
				{
					Id = Guid.NewGuid(),
					Name = request.Name,
					Introduction = request.Introduction,
					Description = request.Description,
					Logo = null,
					Background = null,
					Website = request.Website,
					Hightlight = string.Join("@trimposition@", request.Hightlight),
					OpenTime = request.OpenTime,
					CloseTime = request.CloseTime,
					AvgRating = 0,
					TotalFeedback = 0,
					ExpiredTime = DateTime.Now,
					PricingPlanId = request.PricingPlanId,
					Status = BusinessStatus.Pending.ToString(),
					UserId = Guid.Parse(userId),
					BusinessServices = listService,
					Location = _mapper.Map<Location>(request.Location),
				};

				result.Location.Status = Status.Active.ToString();

				await _unitOfWork.GetRepository<Business>().InsertAsync(result);
				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();

				return result.Id.ToString();
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<string> UpdateBusinessImage(UpdateBusinessImageRequest request)
		{
			Business business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == request.BusinessId);

			if (business == null)
			{
				throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);
			}

			if (!request.BusinessImages.Any() && request.Logo == null && request.Background == null)
			{
				throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNothingChange);
			}

			_unitOfWork.BeginTransaction();
			try
			{
				if (request.BusinessImages.Any())
				{
					var imageUrls = await _uploadImageService.UploadListImageAsync(request.BusinessImages);

					List<BusinessImage> images = new List<BusinessImage>();

					foreach (var url in imageUrls)
					{
						images.Add(new BusinessImage
						{
							BusinessId = request.BusinessId,
							ImageUrl = url,
							Status = Status.Active.ToString()
						});
					}
					_unitOfWork.GetRepository<BusinessImage>().InsertRange(images);
				}

				if (request.Logo != null || request.Background != null)
				{
					var logoTask = request.Logo != null ? _uploadImageService.UploadImageAsync(request.Logo) : Task.FromResult<string>(null);
					var backgroundTask = request.Background != null ? _uploadImageService.UploadImageAsync(request.Background) : Task.FromResult<string>(null);

					await Task.WhenAll(logoTask, backgroundTask);

					if (request.Logo != null) business.Logo = logoTask.Result;
					if (request.Background != null) business.Background = backgroundTask.Result;
				}

				await _unitOfWork.SaveAsync();
				_unitOfWork.CommitTransaction();

				return "Successful";
			}
			catch
			{
				_unitOfWork.RollBack();
				throw;
			}
		}

		public async Task<GetBusinessDetailResponse> GetBusinessDetail(Guid id)
		{
			var business = await _unitOfWork.GetRepository<Business>().Entities
				.Include(b => b.Events)
				.Include(b => b.Services)
				.Include(b => b.BusinessServices)
					.ThenInclude(bs => bs.ServiceType)
				.Include(b => b.Images)
				.Include(b => b.Feedbacks)
					.ThenInclude(f => f.Images)
				.Include(b => b.Location)
				.FirstOrDefaultAsync(s => s.Id == id);

			if (business == null)
				throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			var result = _mapper.Map<GetBusinessDetailResponse>(business);

			result.Types = _mapper.Map<List<BusinessTypeResponse>>(business.BusinessServices);

			return result;
		}

		public async Task<BasePaginatedList<GetBusinessByLocationResponse>> GetListBusinessByLocation(GetBusinessByLocationRequest request)
		{
			var query = _unitOfWork.GetRepository<Business>().Entities.Include(b => b.Location).Where(
							p =>
							p.Location.CountryName == request.CountryName &&
							(string.IsNullOrEmpty(request.ProvinceName) || p.Location.ProvinceName == request.ProvinceName) &&
							(string.IsNullOrEmpty(request.DistrictName) || p.Location.DistrictName == request.DistrictName) &&
							(string.IsNullOrEmpty(request.WardName) || p.Location.WardName == request.WardName));

			query = query.OrderBy(s => s.PricingPlan.Level);

			if (request.SortBy == SortByEnum.MostReview)
			{
				query = ((IOrderedQueryable<Business>)query).ThenByDescending(s => s.TotalFeedback);
			}
			else
			{
				query = ((IOrderedQueryable<Business>)query).ThenByDescending(s => s.AvgRating);
			}

			var result = await _unitOfWork.GetRepository<Business>().GetPagging(query, request.PageIndex, request.PageSize);

			return _mapper.Map<BasePaginatedList<GetBusinessByLocationResponse>>(result);
		}

		public async Task<BasePaginatedList<GetBusinessOfUserResponse>> GetListBusinessByUserId(int pageIndex, int pageSize)
		{
			var userId = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
			if (userId == null)
			{
				throw new BaseException(HttpStatusCode.Unauthorized.ToString(), ErrorMessages.ErrorMessageUserNotFound);
			}

			var query = _unitOfWork.GetRepository<Business>().Entities
														.Include(b => b.Location)
														.Include(b => b.PricingPlan).Where(s => s.UserId == Guid.Parse(userId));

			var result = await _unitOfWork.GetRepository<Business>().GetPagging(query, pageIndex, pageSize);

			return _mapper.Map<BasePaginatedList<GetBusinessOfUserResponse>>(result);
		}
	}
}
