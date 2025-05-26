namespace LocalExplorer.Services.DTOs.PricingPlanDTO
{
	public class GetPricingPlanRequest
	{
		public Guid Id { get; set; }
		public string Name { get; set; }
		public int Level { get; set; }
		public double Fee { get; set; }
		public string Features { get; set; }
	}
}
