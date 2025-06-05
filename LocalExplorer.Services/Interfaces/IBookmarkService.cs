using LocalExplorer.Services.DTOs.BookmarkDTO;
using LocalExplorer.Services.DTOs.BusinessDTO;

namespace LocalExplorer.Services.Interfaces
{
	public interface IBookmarkService
	{
		Task<BasePaginatedList<GetBookmarkResponse>> GetBookmarks(Guid id, int index, int pagesize);
		Task<string> CreateBookmark(CreateBookmarkRequest request);
		Task<string> DeleteBookmark(Guid id);
	}
}
