using LocalExplorer.Services.DTOs.BusinessDTO;

namespace LocalExplorer.Services.DTOs.BookmarkDTO
{
	public class GetBookmarkResponse
	{
		public Guid Id { get; set; }
		public GetBusinessByLocationResponse Business { get; set; }
	}
}
