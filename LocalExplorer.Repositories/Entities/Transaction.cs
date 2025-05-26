namespace LocalExplorer.Repositories.Entities
{
	public class Transaction : BaseEntity
	{
		public long OrderCode { get; set; } //orderCode
		public string? Type { get; set; } //Business, Customer
		public double Amount { get; set; }
		public string? AccountNumber { get; set; }
		public string Description { get; set; }
		public string? Currency { get; set; }
		public string? PaymentLinkId { get; set; } //paymentLinkId
		public DateTimeOffset? ExpiredAt { get; set; } //expiredAt
		public string? CheckoutUrl { get; set; } //checkoutUrl
		public string? QRCode { get; set; } //qrCode
		public string? ReturnMessage { get; set; } //desc
		public int? ReturnCode { get; set; }//code
		public DateTimeOffset? PaidAt { get; set; } //transactionDateTime
		public string Status { get; set; } = PaymentStatus.Pending.ToString(); //status 
		public Guid? BusinessId { get; set; }
		public Guid? PricingPlanId { get; set; }
		public Guid UserId { get; set; }
		public virtual User User { get; set; }
	}
}
