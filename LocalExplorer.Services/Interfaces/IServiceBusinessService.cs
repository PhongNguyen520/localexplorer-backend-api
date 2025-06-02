using LocalExplorer.Services.DTOs.BusinessServiceDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IServiceBusinessService
	{
		Task<string> CreateBusinessService(CreateServiceRequest request);
		Task<string> UpdateBusinessService(UpdateServiceRequest request);
		Task<string> DeleteBusinessService(Guid id);
	}
}
