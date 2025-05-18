namespace LocalExplorer.Repositories.Entities
{
	public class BusinessImage : BaseEntity
	{
		public string ImageUrl { get; set; }
		public Status Status { get; set; }
		public Guid BusinessId { get; set; }
		public virtual Business Business { get; set; }
	}
}
