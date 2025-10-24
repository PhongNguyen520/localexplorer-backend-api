using LocalExplorer.Repositories.Entities;
using LocalExplorer.Repositories.Interfaces;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace LocalExplorer.Services.Services
{
	public class BusinessProfileService : IBusinessProfileService
	{
		private readonly IUnitOfWork _unitOfWork;
        private readonly IUserContextService _userContextService;
        private readonly IUploadImageService _uploadImageService;
		private readonly IMapper _mapper;
        private readonly ICacheService _cache;
        private readonly TimeSpan _cacheDuration = TimeSpan.FromMinutes(10);

        public BusinessProfileService(IUnitOfWork unitOfWork, IMapper mapper, IUserContextService userContextService, IUploadImageService uploadImageService, ICacheService cache)
		{
			_unitOfWork = unitOfWork;
			_mapper = mapper;
            _userContextService = userContextService;
            _uploadImageService = uploadImageService;
			_cache = cache;
		}

		public async Task<string> CreateBusiness(CreateBusinessRequest request)
		{
            var userId = _userContextService.GetUserId();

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
					FavoriteCount = 0,
					Cost = request.Cost,
					AvgRating = 0,
					TotalFeedback = 0,
					ExpiredTime = DateTime.Now,
					PricingPlanId = request.PricingPlanId,
					Status = BusinessStatus.Pending.ToString(),
					UserId = userId,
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
			Business business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == request.BusinessId) ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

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

		public async Task<string> UpdateBusinessProfile(Guid id, UpdateBusinessProfileRequest request)
		{
            var userId = _userContextService.GetUserId();

            Business business = await _unitOfWork.GetRepository<Business>().Entities.FirstOrDefaultAsync(s => s.Id == id) ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			if (!business.UserId.Equals(userId)) throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);

			_unitOfWork.BeginTransaction();
			try
			{
				_mapper.Map(request, business);
				if (request.Hightlight.IsNullOrEmpty())
				{
					business.Hightlight = null;
				}
				else
				{
					business.Hightlight = string.Join("@trimposition@", request.Hightlight);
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

        public async Task<GetLocationResponse> GetBusinessLocation(Guid id)
        {
            var userId = _userContextService.GetUserId();

            var location = await _unitOfWork.GetRepository<Business>().Entities.Where(s => s.Id == id).Select(s => s.Location).FirstOrDefaultAsync() ??
                                    throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			return _mapper.Map<GetLocationResponse>(location);
        }

        public async Task<string> UpdateBusinessLocation(Guid id, UpdateLocationRequest request)
        {
            var location = await _unitOfWork.GetRepository<Location>().Entities.FirstOrDefaultAsync(s => s.Id == id) ??
                                    throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);
			var businessId = location.BusinessId;
            _unitOfWork.BeginTransaction();
            try
            {
                _mapper.Map(request, location);
				location.Id = id;
				location.BusinessId = businessId;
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

        public async Task<string> UpdateLogoImage(IFormFile logo, Guid businessId)
		{
            var userId = _userContextService.GetUserId();

            Business business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == businessId) ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			if (!business.UserId.Equals(userId)) throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);

			business.Logo = await _uploadImageService.UploadImageAsync(logo);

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

		public async Task<string> UpdateBackgroundImage(IFormFile background, Guid businessId)
		{
            var userId = _userContextService.GetUserId();

            Business business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == businessId) ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			if (!business.UserId.Equals(userId)) throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);

			business.Background = await _uploadImageService.UploadImageAsync(background);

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

		public async Task<string> AddBusinessImage(List<IFormFile> imgList, Guid businessId)
		{
            var userId = _userContextService.GetUserId();

            Business business = await _unitOfWork.GetRepository<Business>().FirstOrDefaultAsync(s => s.Id == businessId) ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			if (!business.UserId.Equals(userId)) throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			if (imgList == null || !imgList.Any()) throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNothingChange);

			List<string> images = await _uploadImageService.UploadListImageAsync(imgList);
            if (business.Images == null)
                business.Images = new List<BusinessImage>();
            _unitOfWork.BeginTransaction();
			try
			{
				foreach (var image in images)
				{
					business.Images.Add(new BusinessImage()
					{
						Id = Guid.NewGuid(),
						BusinessId = businessId,
						ImageUrl = image,
						Status = Status.Active.ToString(),
						CreatedTime = DateTime.UtcNow,
					});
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

		public async Task<string> DeleteBusinessImage(List<Guid> imgList, Guid businessId)
		{
            var userId = _userContextService.GetUserId();

            var business = _unitOfWork.GetRepository<Business>().Entities.Include(s => s.Images).FirstOrDefaultAsync(s => s.Id == businessId).Result ??
									throw new BaseException(HttpStatusCode.NotFound.ToString(), ErrorMessages.ErrorMessageBusinessNotFound);

			if (!business.UserId.Equals(userId)) throw new BaseException(HttpStatusCode.Forbidden.ToString(), ErrorMessages.ErrorMessageNoPermission);
			if (imgList == null || !imgList.Any()) throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageNothingChange);

			_unitOfWork.BeginTransaction();
			try
			{
				foreach (var item in imgList)
				{
					var image = business.Images.FirstOrDefault(s => s.Id == item) ?? throw new BaseException(HttpStatusCode.BadRequest.ToString(), ErrorMessages.ErrorMessageFileNotFound); ;
					await _unitOfWork.GetRepository<BusinessImage>().DeleteAsync(item);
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

		public async Task<List<Business>> StopBusiness()
		{
            var businesses = _unitOfWork.GetRepository<Business>().Entities.Where(s => s.ExpiredTime.Date == DateTime.Now.Date);
            _unitOfWork.BeginTransaction();
            try
            {
                foreach(var business in businesses)
				{
					business.Status = Status.InActive.ToString();
				}
                await _unitOfWork.SaveAsync();
                _unitOfWork.CommitTransaction();
                return businesses.ToList();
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
            //         string[] parts = (request.SearchTerm ?? "").Split(", ");
            //         string country = parts.ElementAtOrDefault(0);
            //         string? province = parts.ElementAtOrDefault(1);
            //         string? district = parts.ElementAtOrDefault(2);
            //         string? ward = parts.ElementAtOrDefault(3);

            //         var query = _unitOfWork.GetRepository<Business>()
            //             .Entities
            //             .Include(b => b.Location)
            //             .Include(b => b.BusinessServices)
            //             .Where(p => p.Cost >= request.MinCost && p.Cost <= request.MaxCost);

            //         if (!string.IsNullOrEmpty(country))
            //             query = query.Where(p => p.Location.CountryName.Contains(country) || country.Contains(p.Location.CountryName));

            //         if (!string.IsNullOrEmpty(province))
            //         {
            //             query = query.Where(p => p.Location.ProvinceName.Contains(province) || province.Contains(p.Location.ProvinceName));

            //             if (!string.IsNullOrEmpty(district))
            //             {
            //                 query = query.Where(p => p.Location.DistrictName.Contains(district) || district.Contains(p.Location.DistrictName));

            //                 if (!string.IsNullOrEmpty(ward))
            //                     query = query.Where(p => p.Location.WardName.Contains(ward) || ward.Contains(p.Location.WardName));
            //             }
            //         }

            //         if (request.ServiceTypeId.HasValue)
            //         {
            //             query = query.Where(p => p.BusinessServices.Any(x => x.ServiceTypeId == request.ServiceTypeId));
            //         }

            //         if (!request.SearchName.IsNullOrEmpty())
            //{
            //	query = query.Where(s => s.Name.Contains(request.SearchName));
            //}

            //         var userRole = _userContextService.GetUserRole();

            //         if (userRole == RoleEnum.Traveler.ToString())
            //         {
            //             query = query.Where(s => s.Status == Status.Active.ToString());
            //         }

            //         IOrderedQueryable<Business> orderedQuery = query.OrderBy(p => p.PricingPlan.Level);

            //         orderedQuery = request.SortBy == SortByEnum.MostReview
            //             ? orderedQuery.ThenByDescending(p => p.TotalFeedback)
            //             : orderedQuery.ThenByDescending(p => p.AvgRating);

            //         var result = await _unitOfWork.GetRepository<Business>()
            //             .GetPagging(orderedQuery, request.PageIndex, request.PageSize);

            //         return _mapper.Map<BasePaginatedList<GetBusinessByLocationResponse>>(result);

            var userRole = _userContextService.GetUserRole();

            // 1. Tạo cache key từ tham số request + role
            var cacheKey = $"business:list:{userRole}:{request.SearchTerm}:{request.MinCost}:{request.MaxCost}:{request.ServiceTypeId}:{request.SearchName}:{request.SortBy}:{request.PageIndex}:{request.PageSize}";

            // 2. Thử lấy từ cache
            var cachedData = await _cache.GetAsync<BasePaginatedList<GetBusinessByLocationResponse>>(cacheKey);
            if (cachedData != null)
                return cachedData;

            // 3. Build query
            string[] parts = (request.SearchTerm ?? "").Split(", ");
            string country = parts.ElementAtOrDefault(0);
            string? province = parts.ElementAtOrDefault(1);
            string? district = parts.ElementAtOrDefault(2);
            string? ward = parts.ElementAtOrDefault(3);

            var query = _unitOfWork.GetRepository<Business>()
                .Entities
                .Include(b => b.Location)
                .Include(b => b.BusinessServices)
                .Where(p => p.Cost >= request.MinCost && p.Cost <= request.MaxCost);

            if (!string.IsNullOrEmpty(country))
                query = query.Where(p => p.Location.CountryName.Contains(country) || country.Contains(p.Location.CountryName));

            if (!string.IsNullOrEmpty(province))
            {
                query = query.Where(p => p.Location.ProvinceName.Contains(province) || province.Contains(p.Location.ProvinceName));

                if (!string.IsNullOrEmpty(district))
                {
                    query = query.Where(p => p.Location.DistrictName.Contains(district) || district.Contains(p.Location.DistrictName));

                    if (!string.IsNullOrEmpty(ward))
                        query = query.Where(p => p.Location.WardName.Contains(ward) || ward.Contains(p.Location.WardName));
                }
            }

            if (request.ServiceTypeId.HasValue)
            {
                query = query.Where(p => p.BusinessServices.Any(x => x.ServiceTypeId == request.ServiceTypeId));
            }

            if (!request.SearchName.IsNullOrEmpty())
            {
                query = query.Where(s => s.Name.Contains(request.SearchName));
            }

            if (userRole == RoleEnum.Traveler.ToString())
            {
                query = query.Where(s => s.Status == Status.Active.ToString());
            }

            IOrderedQueryable<Business> orderedQuery = query.OrderBy(p => p.PricingPlan.Level);

            orderedQuery = request.SortBy == SortByEnum.MostReview
                ? orderedQuery.ThenByDescending(p => p.TotalFeedback)
                : orderedQuery.ThenByDescending(p => p.AvgRating);

            // 4. Lấy từ DB
            var result = await _unitOfWork.GetRepository<Business>()
                .GetPagging(orderedQuery, request.PageIndex, request.PageSize);

            var mappedResult = _mapper.Map<BasePaginatedList<GetBusinessByLocationResponse>>(result);

            // 5. Lưu vào cache với TTL 2 phút
            await _cache.SetAsync(cacheKey, mappedResult, TimeSpan.FromMinutes(2));

            return mappedResult;
        }


        public async Task<BasePaginatedList<GetBusinessOfUserResponse>> GetListBusinessByUserId(int pageIndex, int pageSize)
		{
            var userId = _userContextService.GetUserId();

            var query = _unitOfWork.GetRepository<Business>().Entities
														.Include(b => b.Location)
														.Include(b => b.PricingPlan).Where(s => s.UserId == userId);

			var result = await _unitOfWork.GetRepository<Business>().GetPagging(query, pageIndex, pageSize);

			return _mapper.Map<BasePaginatedList<GetBusinessOfUserResponse>>(result);
		}
	}
}
