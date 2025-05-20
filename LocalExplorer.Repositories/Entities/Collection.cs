 namespace LocalExplorer.Repositories.Entities
{
	public class Collection : BaseEntity
	{
		public string Name { get; set; }
		public string Note { get; set; }
		public string Status { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
		public virtual ICollection<Bookmark> Bookmarks { get; set; }
	}
}
