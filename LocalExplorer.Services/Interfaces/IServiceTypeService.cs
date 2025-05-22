using LocalExplorer.Services.DTOs.ServiceTypeDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IServiceTypeService
	{
		Task<List<ServiceResponse>> GetServiceTypeList();
		Task<List<ServiceResponse>> AdminGetServiceTypeList();
		Task<ServiceResponse> CreateServiceType(CreateServiceRequest request);
	}
}
