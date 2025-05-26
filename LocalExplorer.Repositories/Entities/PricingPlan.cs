namespace LocalExplorer.Repositories.Entities
{
	public class PricingPlan : BaseEntity
	{
		public string Name { get; set; }
		public int Level { get; set; }
		public double Fee { get; set; }
		public string Features { get; set; }
		public string Target { get; set; }
		public int Schedule { get; set; } = 0;
		public string Status { get; set; }
		public virtual ICollection<Business> Businesses { get; set; }
	}
}
