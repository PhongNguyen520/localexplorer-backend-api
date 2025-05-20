 namespace LocalExplorer.Repositories.Entities
{
	public class BusinessService : BaseEntity
	{
		public Guid BusinessId { get; set; }
		public Guid ServiceTypeId { get; set; }
		public string Status { get; set; }
		public virtual Business Business { get; set; }
		public virtual ServiceType ServiceType { get; set; }
	}
}
