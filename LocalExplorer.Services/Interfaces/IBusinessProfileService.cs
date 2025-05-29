using LocalExplorer.Services.DTOs.BusinessDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IBusinessProfileService
	{
		Task<string> CreateBusiness(CreateBusinessRequest request);
		Task<string> UpdateBusinessImage(UpdateBusinessImageRequest request);
		Task<GetBusinessDetailResponse> GetBusinessDetail(Guid id);
		Task<BasePaginatedList<GetBusinessByLocationResponse>> GetListBusinessByLocation(GetBusinessByLocationRequest request);
		Task<BasePaginatedList<GetBusinessOfUserResponse>> GetListBusinessByUserId(int pageIndex, int pageSize);
	}
}
