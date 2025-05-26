
namespace LocalExplorer.Services.DTOs.PayOSDTO
{
	public class CreatePaymentLinkRequest
	{
		public string productName { get; set; }
		public string type { get; set; }
		public double amount { get; set; }
	}

}
