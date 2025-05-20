namespace LocalExplorer.Repositories.Entities
{
	public class Bookmark : BaseEntity
	{
		public string Note { get; set; }
		public string Status { get; set; }
		public Guid BusinessId { get; set; }
		public virtual Business Business { get; set; }
		public Guid CollectionId { get; set; }
		public virtual Collection Collection { get; set; }
	}
}
