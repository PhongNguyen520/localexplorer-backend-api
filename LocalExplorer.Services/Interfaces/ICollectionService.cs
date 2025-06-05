using LocalExplorer.Services.DTOs.CollectionDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface ICollectionService
	{
		Task<BasePaginatedList<GetCollectionResponse>> GetCollections(int index, int pagesize);
		Task<string> CreateCollection(CreateCollectionRequest request);
		Task<string> DeleteCollection(Guid id);
	}
}
