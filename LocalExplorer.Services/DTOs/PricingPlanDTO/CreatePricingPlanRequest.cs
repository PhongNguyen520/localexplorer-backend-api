namespace LocalExplorer.Services.DTOs.PricingPlanDTO
{
	public class CreatePricingPlanRequest
	{
		public string Name { get; set; }
		public int Level { get; set; }
		public double Fee { get; set; }
		public string Features { get; set; }
		public string Target { get; set; }
	}
}
