using Net.payOS.Types;
using Transaction = LocalExplorer.Repositories.Entities.Transaction;

namespace LocalExplorer.Services.Interfaces
{
	public interface IPayOSService
	{
		Task<string> CreatePaymentLink(Guid pricingPlanId, Guid? businessId);
		Task<Transaction> HandlePaymentWebhook(WebhookType webhookData);
		Task<string> ConfirmWebhook(WebhookURL body);

	}
}
