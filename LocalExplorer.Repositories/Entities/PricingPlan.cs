namespace LocalExplorer.Repositories.Entities
{
	public class PricingPlan : BaseEntity
	{
		public int Level { get; set; }
		public double Fee { get; set; }
		public string Features { get; set; }
		public Status Status { get; set; }
		public virtual ICollection<Business> Businesses { get; set; }
	}
}
