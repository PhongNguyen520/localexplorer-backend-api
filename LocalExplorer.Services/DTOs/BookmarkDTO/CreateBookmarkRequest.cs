using LocalExplorer.Services.DTOs.CollectionDTO;

namespace LocalExplorer.Services.DTOs.BookmarkDTO
{
	public class CreateBookmarkRequest
	{
		public Guid BusinessId { get; set; }
		public Guid? CollectionId { get; set; }
		public CreateCollectionRequest? Collection { get; set; }
	}
}
