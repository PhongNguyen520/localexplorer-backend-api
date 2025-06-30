namespace LocalExplorer.Services.Interfaces
{
	public interface IBusinessProfileService
	{
		Task<string> CreateBusiness(CreateBusinessRequest request);
		Task<string> UpdateBusinessImage(UpdateBusinessImageRequest request);
		Task<string> UpdateBusinessProfile(Guid id, UpdateBusinessProfileRequest request);
		Task<GetLocationResponse> GetBusinessLocation(Guid id);
		Task<string> UpdateBusinessLocation(Guid id, UpdateLocationRequest request);
        Task<string> UpdateLogoImage(IFormFile logo, Guid businessId);
		Task<string> UpdateBackgroundImage(IFormFile background, Guid businessId);
		Task<string> AddBusinessImage(List<IFormFile> imgList, Guid businessId);
		Task<string> DeleteBusinessImage(List<Guid> imgList, Guid businessId);
		Task<List<Business>> StopBusiness();
		Task<GetBusinessDetailResponse> GetBusinessDetail(Guid id);
		Task<BasePaginatedList<GetBusinessByLocationResponse>> GetListBusinessByLocation(GetBusinessByLocationRequest request);
		Task<BasePaginatedList<GetBusinessOfUserResponse>> GetListBusinessByUserId(int pageIndex, int pageSize);
	}
}
