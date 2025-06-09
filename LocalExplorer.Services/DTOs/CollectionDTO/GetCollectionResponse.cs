namespace LocalExplorer.Services.DTOs.CollectionDTO
{
	public class GetCollectionResponse
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public string Note { get; set; }
		public int BookmarkCount { get; set; }
	}
}
