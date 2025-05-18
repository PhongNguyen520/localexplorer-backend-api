 namespace LocalExplorer.Repositories.Entities
{
	public class Service : BaseEntity
	{
		public string Name { get; set; }
		public string Description { get; set; }
		public double Price { get; set; }
		public float Discount { get; set; }
		public bool Availability { get; set; }
		public TimeOnly Duration { get; set; }
		public string Inclusions { get; set; }
		public string Exclustions { get; set; }
		public string Condition { get; set; }
		public Status Status { get; set; }
		public Guid BusinessId { get; set; }
		public virtual Business Business { get; set; }
	}
}
