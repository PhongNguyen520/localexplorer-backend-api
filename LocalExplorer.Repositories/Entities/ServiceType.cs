 namespace LocalExplorer.Repositories.Entities
{
	public class ServiceType : BaseEntity
	{
		public string Name { get; set; }
		public string Icon { get; set; }
		public string Description { get; set; }
		public string Status { get; set; }
		public virtual ICollection<BusinessService> BusinessServices { get; set; }
	}
}
