using LocalExplorer.Services.DTOs.BusinessTypeDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IServiceTypeService
	{
		Task<List<BusinessTypeResponse>> GetServiceTypeList();
		Task<List<BusinessTypeResponse>> AdminGetServiceTypeList();
		Task<BusinessTypeResponse> CreateServiceType(CreateBusinessTypeRequest request);
	}
}
